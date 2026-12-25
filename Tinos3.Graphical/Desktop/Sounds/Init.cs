using Cosmos.Kernel.System.Audio;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Tinos.Api.Common.Graphics.Windows;
using Tinos3.Api.Graphical.Utils.MsgBox;
using Tinos3.Api.Utilities;

namespace Tinos3.Graphical.Desktop.Sounds
{
    internal class Init
    {
        // Lets play sounds when the desktop is initialized, like a startup sound or something similar.
        internal static void InitSounds()
        {
            AudioDevice? output = AudioManager.Primary;
            if (output is null)
            {
                PanicHandler.Panic("No audio output: attach one with cosmos run --audio intel-hda", "NO_AUDIO_OUTPUT_DEVICE");
                return;
            }

            Task.Run(() =>
            {
                Console.Beep(440, 500);

                // Playing sounds, WAV files not yet, future release as i am not making the chime, tried, it was horrible to listen to, so i just used the beep sound. I will make a better sound in the future release.

                int[] notes = { 262, 294, 330, 349, 392, 440, 494, 523, 587, 659, 698, 784, 880, 988, 1046 };
                foreach (int note in notes)
                {
                    Console.Beep(note, 250);
                }
            });
        }
    }
}
