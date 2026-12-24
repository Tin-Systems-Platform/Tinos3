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

            // TODO: Not do this in this way, this is a test for this method, custom WAV files should be used instead of beeps, and this should be a startup sound.
            int[] notes = { 262, 294, 330, 349, 392, 440, 494, 523 };
            foreach (int note in notes)
            {
                Console.Beep(note, 250);
            }
        }
    }
}
