using Cosmos.Kernel.System.Audio;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tinos3.Audio
{
    public class AudioSystemInitializer
    {
        public static void CheckAudioDevices()
        {
            if (!AudioManager.IsEnabled)
            {
                Console.WriteLine("Audio is compiled out (CosmosEnableAudio=false)");
                return;
            }

            AudioDevice? output = AudioManager.Primary;
            if (output is null)
            {
                Console.WriteLine("No audio output: attach one with cosmos run --audio intel-hda");
                return;
            }

            Console.WriteLine("Output:  " + output.Name + " (" + output.DriverName + ")");
            Console.WriteLine("Node:    " + output.NodePath);
            Console.WriteLine("Format:  " + output.SampleRate + " Hz, " + output.Format.Channels + " ch, "
                + (output.Format.ChannelSize * 8) + "-bit");
        }

        public static void TestAudio()
        {
            if (!AudioManager.IsEnabled)
            {
                Console.WriteLine("Audio is compiled out (CosmosEnableAudio=false)");
                return;
            }
            AudioDevice? output = AudioManager.Primary;
            if (output is null)
            {
                Console.WriteLine("No audio output: attach one with cosmos run --audio intel-hda");
                return;
            }
            Console.WriteLine("Playing test sound...");

            int[] notes = { 262, 294, 330, 349, 392, 440, 494, 523 };
            foreach (int note in notes)
            {
                Console.Beep(note, 250);
            }
        }
    }
}
