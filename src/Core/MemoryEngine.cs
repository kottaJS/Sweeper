using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace AgressiveOptimizer.Core
{
    public class MemoryInfo
    {
        public ulong TotalBytes { get; set; }
        public ulong AvailableBytes { get; set; }
        public ulong UsedBytes => TotalBytes > AvailableBytes ? TotalBytes - AvailableBytes : 0;
        public uint UsagePercent { get; set; }
        public ulong SystemCacheBytes { get; set; }
        public ulong CommitTotalBytes { get; set; }
        public ulong CommitLimitBytes { get; set; }
        public uint ProcessCount { get; set; }

        public string TotalFormatted => FormatBytes(TotalBytes);
        public string AvailableFormatted => FormatBytes(AvailableBytes);
        public string UsedFormatted => FormatBytes(UsedBytes);
        public string SystemCacheFormatted => FormatBytes(SystemCacheBytes);
        public string CommitFormatted => $"{FormatBytes(CommitTotalBytes)} / {FormatBytes(CommitLimitBytes)}";

        public static string FormatBytes(ulong bytes)
        {
            double gb = bytes / (1024.0 * 1024.0 * 1024.0);
            if (gb >= 1.0)
            {
                return $"{gb:0.0} GB";
            }
            double mb = bytes / (1024.0 * 1024.0);
            return $"{mb:0} MB";
        }

        public static string FormatBytes(long bytes)
        {
            if (bytes < 0) bytes = 0;
            return FormatBytes((ulong)bytes);
        }
    }

    public class ProcessMemoryItem
    {
        public string Name { get; set; }
        public long WorkingSetBytes { get; set; }
        public int Pid { get; set; }
        public int InstanceCount { get; set; } = 1;
        public string Formatted => MemoryInfo.FormatBytes(WorkingSetBytes);
    }

    public class PurgeResult
    {
        public long FreedBytes { get; set; }
        public int ElapsedMs { get; set; }
        public ulong BeforeUsedBytes { get; set; }
        public ulong AfterUsedBytes { get; set; }
        public string FreedFormatted => MemoryInfo.FormatBytes(FreedBytes);
    }

    public static class MemoryEngine
    {
        private static bool _privilegesEnabled = false;

        public static void EnsurePrivileges()
        {
            if (_privilegesEnabled) return;
            EnablePrivilege(NativeMethods.SE_DEBUG_NAME);
            EnablePrivilege(NativeMethods.SE_PROFILE_SINGLE_PROCESS_NAME);
            EnablePrivilege(NativeMethods.SE_INCREASE_QUOTA_NAME);
            _privilegesEnabled = true;
        }

        private static bool EnablePrivilege(string privName)
        {
            try
            {
                IntPtr hToken;
                if (!NativeMethods.OpenProcessToken(Process.GetCurrentProcess().Handle, NativeMethods.TOKEN_ADJUST_PRIVILEGES | NativeMethods.TOKEN_QUERY, out hToken))
                    return false;

                try
                {
                    NativeMethods.LUID luid;
                    if (!NativeMethods.LookupPrivilegeValue(null, privName, out luid))
                        return false;

                    NativeMethods.TOKEN_PRIVILEGES tp = new NativeMethods.TOKEN_PRIVILEGES();
                    tp.PrivilegeCount = 1;
                    tp.Privileges.Luid = luid;
                    tp.Privileges.Attributes = NativeMethods.SE_PRIVILEGE_ENABLED;

                    return NativeMethods.AdjustTokenPrivileges(hToken, false, ref tp, 0, IntPtr.Zero, IntPtr.Zero);
                }
                finally
                {
                    NativeMethods.CloseHandle(hToken);
                }
            }
            catch
            {
                return false;
            }
        }

        public static MemoryInfo GetMemoryInfo()
        {
            var info = new MemoryInfo();

            var mem = new NativeMethods.MEMORYSTATUSEX();
            if (NativeMethods.GlobalMemoryStatusEx(mem))
            {
                info.TotalBytes = mem.ullTotalPhys;
                info.AvailableBytes = mem.ullAvailPhys;
                info.UsagePercent = mem.dwMemoryLoad;
            }

            var perf = new NativeMethods.PERFORMANCE_INFORMATION();
            perf.cb = (uint)Marshal.SizeOf(typeof(NativeMethods.PERFORMANCE_INFORMATION));
            if (NativeMethods.GetPerformanceInfo(out perf, perf.cb))
            {
                long pageSize = perf.PageSize.ToInt64();
                if (pageSize > 0)
                {
                    info.SystemCacheBytes = (ulong)(perf.SystemCache.ToInt64() * pageSize);
                    info.CommitTotalBytes = (ulong)(perf.CommitTotal.ToInt64() * pageSize);
                    info.CommitLimitBytes = (ulong)(perf.CommitLimit.ToInt64() * pageSize);
                    info.ProcessCount = perf.ProcessCount;
                }
            }

            return info;
        }

        public static List<ProcessMemoryItem> GetTopProcesses(int count = 20)
        {
            var grouped = new Dictionary<string, ProcessMemoryItem>(StringComparer.OrdinalIgnoreCase);
            IntPtr buffer = IntPtr.Zero;
            try
            {
                int bufSize = 1024 * 1024;
                buffer = Marshal.AllocHGlobal(bufSize);
                int retLen;
                int status = NativeMethods.NtQuerySystemInformation(NativeMethods.SystemProcessInformation, buffer, bufSize, out retLen);

                int retries = 0;
                while (status != 0 && retLen > 0 && retries < 3)
                {
                    Marshal.FreeHGlobal(buffer);
                    bufSize = retLen + 65536;
                    buffer = Marshal.AllocHGlobal(bufSize);
                    status = NativeMethods.NtQuerySystemInformation(NativeMethods.SystemProcessInformation, buffer, bufSize, out retLen);
                    retries++;
                }

                if (status == 0)
                {
                    int imageNameOff = 0x38;
                    int namePtrOff = imageNameOff + (IntPtr.Size == 8 ? 8 : 4);
                    int pidOff = IntPtr.Size == 8 ? 0x50 : 0x44;

                    IntPtr cur = buffer;
                    while (true)
                    {
                        int nextOffset = Marshal.ReadInt32(cur, 0);
                        int pid = Marshal.ReadIntPtr(cur, pidOff).ToInt32();
                        // WorkingSetPrivateSize en offset 0x08 (idéntico a la columna "Memoria" del Administrador de Tareas)
                        long privWs = Marshal.ReadInt64(cur, 8);

                        if (pid > 4 && privWs > 0)
                        {
                            ushort nameLen = (ushort)Marshal.ReadInt16(cur, imageNameOff);
                            IntPtr namePtr = Marshal.ReadIntPtr(cur, namePtrOff);
                            string name = (nameLen > 0 && namePtr != IntPtr.Zero)
                                ? Marshal.PtrToStringUni(namePtr, nameLen / 2)
                                : "System";

                            if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                            {
                                name = name.Substring(0, name.Length - 4);
                            }

                            ProcessMemoryItem existing;
                            if (grouped.TryGetValue(name, out existing))
                            {
                                existing.WorkingSetBytes += privWs;
                                existing.InstanceCount++;
                            }
                            else
                            {
                                grouped[name] = new ProcessMemoryItem
                                {
                                    Name = name,
                                    WorkingSetBytes = privWs,
                                    Pid = pid,
                                    InstanceCount = 1
                                };
                            }
                        }

                        if (nextOffset == 0) break;
                        cur = new IntPtr(cur.ToInt64() + nextOffset);
                    }
                }
            }
            catch { }
            finally
            {
                if (buffer != IntPtr.Zero) Marshal.FreeHGlobal(buffer);
            }

            var list = new List<ProcessMemoryItem>();
            foreach (var item in grouped.Values)
            {
                if (item.WorkingSetBytes > 5 * 1024 * 1024) // Solo procesos con > 5 MB privados
                {
                    list.Add(item);
                }
            }

            list.Sort((a, b) => b.WorkingSetBytes.CompareTo(a.WorkingSetBytes));
            if (list.Count > count)
            {
                list = list.GetRange(0, count);
            }
            return list;
        }

        public static void PurgeStandbyList()
        {
            try
            {
                EnsurePrivileges();
                ExecuteMemoryCommand(NativeMethods.SystemMemoryListCommand.MemoryPurgeStandbyList);
                ExecuteMemoryCommand(NativeMethods.SystemMemoryListCommand.MemoryPurgeLowPriorityStandbyList);
            }
            catch { }
        }

        public static void FlushModifiedList()
        {
            try
            {
                EnsurePrivileges();
                ExecuteMemoryCommand(NativeMethods.SystemMemoryListCommand.MemoryFlushModifiedList);
            }
            catch { }
        }

        public static void PurgeFileCache()
        {
            try
            {
                EnsurePrivileges();
                NativeMethods.SetSystemFileCacheSize((IntPtr)(-1), (IntPtr)(-1), 0);

                var sfi = new NativeMethods.SYSTEM_FILECACHE_INFORMATION
                {
                    MinimumWorkingSet = (IntPtr)(-1),
                    MaximumWorkingSet = (IntPtr)(-1)
                };
                int size = Marshal.SizeOf(typeof(NativeMethods.SYSTEM_FILECACHE_INFORMATION));
                IntPtr ptr = Marshal.AllocHGlobal(size);
                try
                {
                    Marshal.StructureToPtr(sfi, ptr, false);
                    NativeMethods.NtSetSystemInformation(NativeMethods.SystemFileCacheInformationEx, ptr, size);
                    NativeMethods.NtSetSystemInformation(NativeMethods.SystemFileCacheInformation, ptr, size);
                }
                finally
                {
                    Marshal.FreeHGlobal(ptr);
                }
            }
            catch { }
        }

        public static void EmptyAllWorkingSets()
        {
            EnsurePrivileges();

            uint foregroundPid = 0;
            try
            {
                IntPtr fgWindow = NativeMethods.GetForegroundWindow();
                if (fgWindow != IntPtr.Zero)
                {
                    NativeMethods.GetWindowThreadProcessId(fgWindow, out foregroundPid);
                }
            }
            catch { }

            int currentPid = Process.GetCurrentProcess().Id;
            Process[] processes = Process.GetProcesses();
            foreach (Process proc in processes)
            {
                IntPtr hProc = IntPtr.Zero;
                try
                {
                    if (proc.Id <= 4) continue;
                    // No vaciar Sweeper ni la ventana en primer plano (protege juegos activos durante auto-clean)
                    if (proc.Id == currentPid || proc.Id == foregroundPid) continue;

                    string name = proc.ProcessName.ToLowerInvariant();
                    // Proteger solo subsistemas críticos de estabilidad de audio/video/kernel
                    if (name == "audiodg" || name == "csrss" || name == "lsass" ||
                        name == "smss" || name == "wininit" || name == "dwm") continue;

                    hProc = NativeMethods.OpenProcess(
                        NativeMethods.PROCESS_SET_QUOTA | NativeMethods.PROCESS_QUERY_INFORMATION,
                        false,
                        proc.Id
                    );
                    if (hProc != IntPtr.Zero)
                    {
                        NativeMethods.SetProcessWorkingSetSizeEx(hProc, (IntPtr)(-1), (IntPtr)(-1), 0);
                        NativeMethods.EmptyWorkingSet(hProc);
                    }
                }
                catch { }
                finally
                {
                    if (hProc != IntPtr.Zero) NativeMethods.CloseHandle(hProc);
                    try { proc.Dispose(); } catch { }
                }
            }

            try
            {
                ExecuteMemoryCommand(NativeMethods.SystemMemoryListCommand.MemoryEmptyWorkingSets);
            }
            catch { }
        }

        public static void CombineMemoryPages()
        {
            try
            {
                EnsurePrivileges();
                var combineInfo = new NativeMethods.MEMORY_COMBINE_INFORMATION_EX();
                int size = Marshal.SizeOf(typeof(NativeMethods.MEMORY_COMBINE_INFORMATION_EX));
                IntPtr ptr = Marshal.AllocHGlobal(size);
                try
                {
                    Marshal.StructureToPtr(combineInfo, ptr, false);
                    NativeMethods.NtSetSystemInformation(
                        NativeMethods.SystemCombinePhysicalMemoryInformation,
                        ptr,
                        size
                    );
                }
                finally
                {
                    Marshal.FreeHGlobal(ptr);
                }
            }
            catch { }
        }

        public static void ReconcileRegistryCache()
        {
            try
            {
                EnsurePrivileges();
                NativeMethods.NtSetSystemInformation(
                    NativeMethods.SystemRegistryReconciliationInformation,
                    IntPtr.Zero,
                    0
                );
            }
            catch { }
        }

        private static void ExecuteMemoryCommand(NativeMethods.SystemMemoryListCommand command)
        {
            EnsurePrivileges();
            int cmd = (int)command;
            GCHandle handle = GCHandle.Alloc(cmd, GCHandleType.Pinned);
            try
            {
                NativeMethods.NtSetSystemInformation(
                    NativeMethods.SystemMemoryListInformation,
                    handle.AddrOfPinnedObject(),
                    Marshal.SizeOf(typeof(int))
                );
            }
            finally
            {
                handle.Free();
            }
        }

        public static PurgeResult PurgeAll(
            bool purgeStandby = true,
            bool emptyWorkingSets = true,
            bool flushModified = true,
            bool purgeFileCache = true)
        {
            var sw = Stopwatch.StartNew();
            var before = GetMemoryInfo();

            // 1. Combinar páginas físicas idénticas (deduplica RAM compartida entre procesos)
            CombineMemoryPages();

            // 2. Vaciar Working Sets de usuario y kernel (mueve páginas inactivas a Standby/Modified)
            if (emptyWorkingSets)
            {
                EmptyAllWorkingSets();
            }

            // 3. Vaciar caché del sistema de archivos y hives del registro
            if (purgeFileCache)
            {
                PurgeFileCache();
                ReconcileRegistryCache();
            }

            // 4. Volcar páginas modificadas al disco -> pasan a Standby List
            if (flushModified)
            {
                FlushModifiedList();
            }

            // 5. Purgar Standby List (estándar + baja prioridad) para liberar todo lo movido
            if (purgeStandby)
            {
                PurgeStandbyList();
            }

            // 6. Segunda pasada rápida tras asentar transiciones del kernel
            System.Threading.Thread.Sleep(45);
            if (flushModified) FlushModifiedList();
            if (purgeStandby) PurgeStandbyList();
            CombineMemoryPages();

            TrimSelfWorkingSet();

            sw.Stop();
            var after = GetMemoryInfo();

            long freed = 0;
            if (before.UsedBytes > after.UsedBytes)
            {
                freed = (long)(before.UsedBytes - after.UsedBytes);
            }
            else if (before.AvailableBytes < after.AvailableBytes)
            {
                freed = (long)(after.AvailableBytes - before.AvailableBytes);
            }

            return new PurgeResult
            {
                FreedBytes = freed > 0 ? freed : 0,
                ElapsedMs = (int)sw.ElapsedMilliseconds,
                BeforeUsedBytes = before.UsedBytes,
                AfterUsedBytes = after.UsedBytes
            };
        }

        public static void TrimSelfWorkingSet()
        {
            try
            {
                GC.Collect(2, GCCollectionMode.Forced, true, true);
                GC.WaitForPendingFinalizers();
                IntPtr self = Process.GetCurrentProcess().Handle;
                NativeMethods.SetProcessWorkingSetSizeEx(self, (IntPtr)(-1), (IntPtr)(-1), 0);
                NativeMethods.EmptyWorkingSet(self);
            }
            catch { }
        }
    }
}
