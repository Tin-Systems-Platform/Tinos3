using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Tinos3.Audio.Synthesizer
{
    public static class ChimeSynth
    {
        public static byte[] GenerateStartupChimeWav(int sampleRate = 48000, double durationSec = 1.8)
        {
            short channels = 2;
            short bitsPerSample = 16;
            int totalSamples = (int)(sampleRate * durationSec);
            int dataSize = totalSamples * channels * (bitsPerSample / 8);

            // 44-byte standard RIFF/WAV header + raw PCM data
            byte[] wav = new byte[44 + dataSize];
            using (var ms = new MemoryStream(wav))
            using (var bw = new BinaryWriter(ms))
            {
                // RIFF chunk
                bw.Write(new byte[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F' });
                bw.Write(36 + dataSize);
                bw.Write(new byte[] { (byte)'W', (byte)'A', (byte)'V', (byte)'E' });

                // fmt subchunk
                bw.Write(new byte[] { (byte)'f', (byte)'m', (byte)'t', (byte)' ' });
                bw.Write(16); // PCM subchunk size
                bw.Write((short)1); // AudioFormat = 1 (Uncompressed PCM)
                bw.Write(channels);
                bw.Write(sampleRate);
                bw.Write(sampleRate * channels * (bitsPerSample / 8)); // ByteRate
                bw.Write((short)(channels * (bitsPerSample / 8)));     // BlockAlign
                bw.Write(bitsPerSample);

                // data subchunk
                bw.Write(new byte[] { (byte)'d', (byte)'a', (byte)'t', (byte)'a' });
                bw.Write(dataSize);
            }

            // Warm C-Major 9th chord
            double[] freqs = { 261.63, 329.63, 392.00, 493.88, 587.33 };
            double[] delays = { 0.00, 0.08, 0.16, 0.24, 0.32 };

            for (int i = 0; i < totalSamples; i++)
            {
                double t = (double)i / sampleRate;
                double mix = 0.0;

                for (int n = 0; n < freqs.Length; n++)
                {
                    double noteTime = t - delays[n];
                    if (noteTime < 0) continue;

                    double attack = Math.Min(1.0, noteTime / 0.015);
                    double decay = Math.Exp(-noteTime * 2.8);
                    double wave = Math.Sin(2.0 * Math.PI * freqs[n] * noteTime)
                                  + 0.25 * Math.Sin(2.0 * Math.PI * (freqs[n] * 2.0) * noteTime);

                    mix += wave * attack * decay;
                }

                short sample = (short)Math.Clamp(mix * 4500.0, short.MinValue, short.MaxValue);

                int offset = 44 + (i * 4);
                wav[offset] = (byte)(sample & 0xFF);
                wav[offset + 1] = (byte)((sample >> 8) & 0xFF);
                wav[offset + 2] = wav[offset];
                wav[offset + 3] = wav[offset + 1];
            }

            return wav;
        }
    }
}
