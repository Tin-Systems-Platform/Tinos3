using Cosmos.Kernel.System.Audio;
using Cosmos.Kernel.System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Tinos.Api.Common.Graphics.Windows;
using Tinos3.Api.Graphical.Utils.MsgBox;
using Tinos3.Api.Utilities;
using Tinos3.Audio.Synthesizer;

namespace Tinos3.Graphical.Desktop.Sounds
{
    public class Init
    {
        // Lets play sounds when the desktop is initialized, like a startup sound or something similar.
        public static void InitSounds()
        {
            AudioDevice? output = AudioManager.Primary;
            if (output is null)
            {
                PanicHandler.Panic("No audio output: attach one with cosmos run --audio intel-hda", "NO_AUDIO_OUTPUT_DEVICE");
                return;
            }

            Task.Run(() =>
            {
                byte[] wavBytes = ChimeSynth.GenerateStartupChimeWav();
                var stream = MemoryAudioStream.FromWave(wavBytes);

                if (!AudioManager.Play(stream))
                {
                    Log.Write("Failed to play startup chime");
                }
            });

        }
    }
}
