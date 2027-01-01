
using Cosmos.Executable.Lua;
using Cosmos.Kernel.System.Input;
using System;

namespace Tinos3.Abstractions.Applications.Nano
{
    public class NanoMain
    {
        public void Run(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("No file specified.");
                return;
            }

            NanoBuffer buffer = new NanoBuffer();
            buffer.SetText(NanoFileIO.ReadFile(path));

            string savedText = buffer.GetText();

            int cursorX = 0;
            int            cursorY = 0;
            NanoRenderer.Reset();

            while (true)

            {
                NanoRenderer.Draw(
                    path,
                    buffer,
                    savedText,
                    cursorX,
                    cursorY);

                KeyEvent keyInfo = KeyboardManager.ReadKey();

                if (keyInfo.Key == Key.S &&
                    keyInfo.Modifiers.HasFlag(ConsoleModifiers.Control))
                {
                    NanoFileIO.WriteFile(
                        path,
                        buffer.GetText(),
                        overwrite: true);

                    // Update after a confirmed successful save.
                    // NanoFileIO should return success/failure for this.
                    savedText = buffer.GetText();
                    continue;
                }

                if (keyInfo.Key == Key.Q &&
                    keyInfo.Modifiers.HasFlag(ConsoleModifiers.Control))
                {
                    Console.Clear();
                    break;
                }

                if (keyInfo.Key == Key.C &&
                    keyInfo.Modifiers.HasFlag(ConsoleModifiers.Control))
                {
                    NanoRenderer.ShowMessage(
                        $"Lines: {buffer.LineCount}. Press a key...");
                    KeyboardManager.ReadKey();
                    continue;
                }

                if (keyInfo.Key == Key.Escape)
                    break;

                NanoInput.HandleShortcut(
                    keyInfo,
                    buffer,
                    ref cursorX,
                    ref cursorY);

                cursorY = Math.Clamp(cursorY, 0, buffer.LineCount - 1);
                cursorX = Math.Clamp(
                    cursorX, 0, buffer.GetLine(cursorY).Length);
            }

        }

        public static int LuaRun(ILuaState lua)
        {
            string path = lua.ToString(1);

            if (string.IsNullOrWhiteSpace(path))
            {
                path = "default.txt";
                return 0;
            }

            NanoMain nano = new NanoMain();
            nano.Run(path);
            return 0;
        }
    }
}
