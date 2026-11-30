<div align="center">
  <img src="docs/logo.png" alt="Sweeper Logo" width="84" height="84" />
  <h1>Sweeper</h1>
  <p>A lightweight, open-source RAM cleaner for Windows 10 and 11.</p>
  <p>
    <a href="https://github.com/kottaJS/Sweeper/releases/download/v2.0.0/Sweeper.exe">
      <img src="https://img.shields.io/badge/Download-Sweeper.exe-10B981?style=for-the-badge&logo=windows&logoColor=white" alt="Download Sweeper.exe" />
    </a>
  </p>
  <p>
    <a href="#license-and-credits"><img src="https://img.shields.io/badge/License-GPL--3.0-blue?style=flat-square" alt="GPL-3.0 License" /></a>
    <img src="https://img.shields.io/badge/Windows-10%20%26%2011-0078D6?style=flat-square" alt="Windows 10 and 11" />
    <img src="https://img.shields.io/badge/.NET-4.8-512BD4?style=flat-square" alt=".NET 4.8" />
    <img src="https://img.shields.io/badge/Anti--Cheat-Safe-10B981?style=flat-square" alt="Anti-Cheat Safe" />
  </p>
  <p>Created by <a href="https://github.com/KottaJS"><strong>KottaJS</strong></a></p>
</div>

---

**Sweeper** frees unused cached and standby memory using Windows' own memory management APIs. It does not touch the Windows Registry, disable background services, or interfere with games and anti-cheats.

---

## Interface & Usage

### Dashboard

<table>
  <tr>
    <td width="270" align="center">
      <img src="docs/screenshots/dashboard.png" alt="Sweeper Main Screen" width="250" />
    </td>
    <td valign="top">
      <ul>
        <li><strong>Memory Overview:</strong> Shows the percentage of RAM in use along with exact used and available memory.</li>
        <li><strong>Optimize Memory Button:</strong> Frees standby memory, trims idle background apps, and clears cached pages in one click with gentle confirmation sounds.</li>
        <li><strong>Top Processes:</strong> Lists the programs using the most private memory (grouped by app, matching Windows Task Manager).</li>
      </ul>
    </td>
  </tr>
</table>

### Options

<table>
  <tr>
    <td width="270" align="center">
      <img src="docs/screenshots/options.png" alt="Sweeper Options" width="250" /><br/><br/>
      <img src="docs/screenshots/options-notify.png" alt="Notifications and Behavior Options" width="250" />
    </td>
    <td valign="top">
      <p>Scrollable preferences organized into three categories (changes save and apply immediately):</p>
      <ul>
        <li><strong>Automation:</strong> Enable <em>Auto-optimize RAM</em> and set the threshold slider (<code>1% – 100%</code>, default <code>80%</code>).</li>
        <li><strong>Memory Options:</strong> Independently toggle <em>Clean standby memory (Cache)</em>, <em>Trim background apps</em>, <em>Flush modified pages</em>, and <em>Trim file &amp; registry cache</em>.</li>
        <li><strong>Notifications &amp; Behavior:</strong> Mute or unmute <em>Sound effects</em>, toggle <em>Optimization notifications</em>, disable <em>Threshold warning alerts</em>, or toggle <em>Minimize to tray on close (X)</em>.</li>
      </ul>
    </td>
  </tr>
</table>

### Threshold Warnings

<table>
  <tr>
    <td width="270" align="center">
      <img src="docs/screenshots/options-warning.png" alt="Threshold Warning" width="250" />
    </td>
    <td valign="top">
      <p>Sweeper warns you if you drag the auto-clean threshold into an impractical range:</p>
      <ul>
        <li><strong>Below <code>50%</code>:</strong> Windows normally uses 40%–60% RAM at idle. Cleaning below 50% causes repeated purges every 45 seconds, which can make games stutter and force programs to reload data from disk.</li>
        <li><strong><code>50% – 85%</code>:</strong> Recommended range for normal desktop and gaming use.</li>
        <li><strong>Above <code>85%</code>:</strong> Waiting until memory is nearly full leaves very little headroom and increases the risk of freezes or app crashes before cleaning starts.</li>
      </ul>
    </td>
  </tr>
</table>

### Languages

<table>
  <tr>
    <td width="270" align="center">
      <img src="docs/screenshots/language.png" alt="Language Selector" width="250" />
    </td>
    <td valign="top">
      <ul>
        <li><strong>6 Supported Languages:</strong> English (default), Spanish, Portuguese (BR), Japanese, Korean, and Simplified Chinese.</li>
        <li><strong>Instant Switching:</strong> Selecting a language immediately updates every menu, warning banner, push notification, and tray menu item without restarting.</li>
        <li><strong>Attribution:</strong> Includes a direct link to the author's GitHub profile (<code>KottaJS</code>) in the footer across all screens.</li>
      </ul>
    </td>
  </tr>
</table>

### Desktop Notifications

<table>
  <tr>
    <td width="270" align="center">
      <img src="docs/screenshots/toast.png" alt="Desktop Notification" width="260" />
    </td>
    <td valign="top">
      <ul>
        <li><strong>Optimization Summary:</strong> Appears briefly in the bottom-right corner above your taskbar showing how much RAM was freed and your updated usage percentage.</li>
        <li><strong>Non-Intrusive:</strong> Does not steal keyboard or mouse focus, so it will not minimize or interrupt full-screen games.</li>
        <li><strong>Fully Configurable:</strong> Hovering keeps the alert visible, clicking opens Sweeper, and you can turn optimization notifications off anytime in <strong>Options</strong>.</li>
      </ul>
    </td>
  </tr>
</table>

### System Tray Indicator

<table>
  <tr>
    <td width="270" align="center">
      <img src="docs/screenshots/tray.png" alt="System Tray RAM Circle" width="220" />
    </td>
    <td valign="top">
      <ul>
        <li><strong>Live RAM Ring:</strong> Displays your real-time memory usage percentage centered inside a green and red circle directly in the Windows taskbar tray.</li>
        <li><strong>Live Tooltip:</strong> Hovering over the circle shows exact used and total physical memory (for example, <code>11.7 GB / 16.0 GB</code>).</li>
        <li><strong>Quick Actions:</strong> Right-click the tray icon to open Sweeper, run <strong>Clean memory now</strong> without opening the main window, or exit completely.</li>
      </ul>
    </td>
  </tr>
</table>

---

## How It Works (Windows Kernel Level)

Sweeper runs in user mode with Administrator permissions and calls standard Windows memory-management functions (`ntdll.dll`, `psapi.dll`, and `kernel32.dll`). It never installs kernel drivers or injects code into other programs.

1. **Privilege Setup (`MemoryEngine.EnsurePrivileges`):**
   Requests `SeProfileSingleProcessPrivilege`, `SeIncreaseQuotaPrivilege`, and `SeDebugPrivilege` so Windows permits clearing system memory lists and cache bounds.
2. **Physical Page Combining:**
   Calls `NtSetSystemInformation` (`SystemCombinePhysicalMemoryInformation = 130`) to ask Windows to merge identical physical memory pages shared across processes.
3. **Working Set Trimming:**
   Uses `SetProcessWorkingSetSizeEx` and `EmptyWorkingSet` alongside `MemoryEmptyWorkingSets` (`SystemMemoryListInformation = 80`) to release idle pages from background programs.
   - **Active App Protection:** Skips Sweeper itself, the currently focused foreground window (such as an active game), and critical system processes (`dwm`, `csrss`, `lsass`, `smss`, `wininit`, `audiodg`).
4. **File & Registry Cache Cleanup:**
   Resets oversized filesystem buffers via `SetSystemFileCacheSize` and `SystemFileCacheInformationEx` (`81`), and reconciles registry cache pages (`SystemRegistryReconciliationInformation = 155`).
5. **Modified & Standby List Purge:**
   Flushes modified pages (`MemoryFlushModifiedList = 3`) and clears the standard and low-priority Standby Lists (`MemoryPurgeStandbyList = 4`, `MemoryPurgeLowPriorityStandbyList = 5`). Clearing accumulated Standby memory helps prevent micro-stutters on Windows 10 and 11 when RAM fills up during games.

**Anti-Cheat Compatibility:** Because Sweeper never modifies game memory, hooks graphics APIs, or loads unsigned drivers, it is safe to use alongside Riot Vanguard, Easy Anti-Cheat, and BattlEye.

---

## Quick Start & Security Note

1. Download **[Sweeper.exe](https://github.com/kottaJS/Sweeper/releases/download/v2.0.0/Sweeper.exe)** (portable, no installer required).
2. Run it as Administrator (required by Windows to clear Standby memory lists).
3. Click **Optimize Memory**, or enable **Auto-optimize RAM** in **Options**.

> **Note on Windows SmartScreen / Antivirus Alerts:**
> `Sweeper.exe` is an unsigned open-source binary (no commercial code-signing certificate) that requests Administrator rights to trim memory. Because of this, Windows SmartScreen or strict heuristic scanners may display an "unrecognized app" prompt when downloading it for the first time. The entire source code is open in this repository, and you can build `Sweeper.exe` yourself at any time using `build.bat`.

---

## Building from Source

Requires Windows 10/11 and .NET Framework 4.8 (or Visual Studio Build Tools).

```cmd
git clone https://github.com/kottaJS/Sweeper.git
cd Sweeper
build.bat
```

This compiles `Sweeper.exe` directly into the project folder.

---

## License and Credits

Sweeper is released under the **GNU General Public License v3.0 (GPL-3.0)**. See [LICENSE](LICENSE) for full details.

- **Author:** [KottaJS](https://github.com/KottaJS)
- You are free to use, modify, and share this software under GPL-3.0, as long as you **preserve the original copyright and credit to KottaJS** and publish any modified versions under the same open-source GPL-3.0 license.
