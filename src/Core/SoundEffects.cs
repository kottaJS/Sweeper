using System;
using System.IO;
using System.Media;

namespace AgressiveOptimizer.Core
{
    /// <summary>
    /// Generador ligero de efectos de sonido en memoria (sin archivos .wav externos)
    /// </summary>
    public static class SoundEffects
    {
        private static readonly byte[] _clickWav = BuildSweepWav(durationMs: 42, startHz: 540.0, endHz: 860.0, volume: 0.14);
        private static readonly byte[] _doneWav = BuildTwoToneWav();

        public static void PlayOptimizeClick()
        {
            if (!AppSettings.SoundsEnabled) return;
            PlayWavAsync(_clickWav);
        }

        public static void PlayOptimizeDone()
        {
            if (!AppSettings.SoundsEnabled) return;
            PlayWavAsync(_doneWav);
        }

        private static void PlayWavAsync(byte[] wavBytes)
        {
            if (wavBytes == null || wavBytes.Length == 0) return;
            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    using (var ms = new MemoryStream(wavBytes, writable: false))
                    using (var player = new SoundPlayer(ms))
                    {
                        player.PlaySync();
                    }
                }
                catch { }
            });
        }

        private static byte[] BuildSweepWav(int durationMs, double startHz, double endHz, double volume)
        {
            const int sampleRate = 44100;
            int samples = (sampleRate * durationMs) / 1000;
            byte[] pcm = new byte[samples * 2];
            double phase = 0.0;

            for (int i = 0; i < samples; i++)
            {
                double t = (double)i / samples;
                double freq = startHz + (endHz - startHz) * t;
                phase += (2.0 * Math.PI * freq) / sampleRate;

                double env = Math.Sin(Math.Min(1.0, t * 8.0) * (Math.PI * 0.5)) * Math.Pow(1.0 - t, 1.8);
                short val = (short)(Math.Sin(phase) * env * volume * short.MaxValue);
                pcm[i * 2] = (byte)(val & 0xFF);
                pcm[i * 2 + 1] = (byte)((val >> 8) & 0xFF);
            }

            return WrapPcmAsWav(pcm, sampleRate);
        }

        private static byte[] BuildTwoToneWav()
        {
            const int sampleRate = 44100;
            int durationMs = 210;
            int samples = (sampleRate * durationMs) / 1000;
            byte[] pcm = new byte[samples * 2];

            for (int i = 0; i < samples; i++)
            {
                double tSec = (double)i / sampleRate;
                double note1Env = tSec < 0.11 ? Math.Sin(Math.Min(1.0, tSec / 0.01) * Math.PI * 0.5) * Math.Exp(-tSec * 24.0) : 0.0;
                double note2Start = tSec - 0.065;
                double note2Env = note2Start > 0 ? Math.Sin(Math.Min(1.0, note2Start / 0.01) * Math.PI * 0.5) * Math.Exp(-note2Start * 18.0) : 0.0;

                double s = Math.Sin(2.0 * Math.PI * 587.33 * tSec) * note1Env * 0.12
                         + (note2Start > 0 ? Math.Sin(2.0 * Math.PI * 880.0 * note2Start) * note2Env * 0.14 : 0.0);

                short val = (short)Math.Max(short.MinValue, Math.Min(short.MaxValue, s * short.MaxValue));
                pcm[i * 2] = (byte)(val & 0xFF);
                pcm[i * 2 + 1] = (byte)((val >> 8) & 0xFF);
            }

            return WrapPcmAsWav(pcm, sampleRate);
        }

        private static byte[] WrapPcmAsWav(byte[] pcm, int sampleRate)
        {
            using (var ms = new MemoryStream(44 + pcm.Length))
            using (var bw = new BinaryWriter(ms))
            {
                bw.Write(new[] { 'R', 'I', 'F', 'F' });
                bw.Write(36 + pcm.Length);
                bw.Write(new[] { 'W', 'A', 'V', 'E' });
                bw.Write(new[] { 'f', 'm', 't', ' ' });
                bw.Write(16);
                bw.Write((short)1); // PCM
                bw.Write((short)1); // Mono
                bw.Write(sampleRate);
                bw.Write(sampleRate * 2);
                bw.Write((short)2);
                bw.Write((short)16);
                bw.Write(new[] { 'd', 'a', 't', 'a' });
                bw.Write(pcm.Length);
                bw.Write(pcm);
                bw.Flush();
                return ms.ToArray();
            }
        }
    }
}
