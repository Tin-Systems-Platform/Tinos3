
using System;

namespace Tinos3.Abstractions.Applications.Nano
{
    public static class NanoRenderer
    {
        private const int ConsoleWidth = 80;
        private const int ConsoleHeight = 25;

        private const int HeaderRow = 0;
        private const int EditorStartRow = 1;
        private const int StatusRow = ConsoleHeight - 2;
        private const int ShortcutsRow = ConsoleHeight - 1;
        private const int EditorHeight = StatusRow - EditorStartRow;
        private const int LineNumberWidth = 5;

        private static string? previousHeader;
        private static readonly string?[] previousBufferRows = new string?[EditorHeight];
        private static string? previousStatus;
        private static string? previousShortcuts;

        public static void Reset()
        {
            previousHeader = null;
            Array.Clear(previousBufferRows, 0, previousBufferRows.Length);
            previousStatus = null;
            previousShortcuts = null;
        }

        public static void ShowMessage(string message)
        {
            string rendered = FitToWidth(message, ConsoleWidth);
            DrawRowIfChanged(rendered, ref previousStatus, StatusRow);
        }

        public static void Draw(
            string path,
            NanoBuffer buffer,
            string savedText,
            int cursorX,
            int cursorY)
        {
            if (previousHeader == null)
                Console.Clear();

            bool modified = buffer.GetText() != savedText;
            DrawHeader(path, modified);
            DrawBuffer(buffer);
            DrawStatus(cursorX, cursorY);
            DrawShortcuts();

            int screenX = Math.Clamp(
                LineNumberWidth + cursorX,
                0,
                ConsoleWidth - 1);

            int screenY = Math.Clamp(
                EditorStartRow + cursorY,
                EditorStartRow,
                StatusRow - 1);

            Console.SetCursorPosition(screenX, screenY);
        }

        private static void DrawHeader(string path, bool modified)
        {
            string title = $" Tinos3 Nano - {path}";
            if (modified)
                title += " [MODIFIED]";

            string rendered = FitToWidth(title, ConsoleWidth);
            DrawRowIfChanged(rendered, ref previousHeader, HeaderRow);
        }

        private static void DrawBuffer(NanoBuffer buffer)
        {
            int availableTextWidth = ConsoleWidth - LineNumberWidth;

            for (int row = 0; row < EditorHeight; row++)
            {
                string content = row < buffer.LineCount
                    ? $"{row + 1,4} {FitToWidth(buffer.GetLine(row), availableTextWidth)}"
                    : string.Empty;
                string rendered = FitToWidth(content, ConsoleWidth);

                if (rendered != previousBufferRows[row])
                {
                    DrawRow(rendered, previousBufferRows[row], EditorStartRow + row);
                    previousBufferRows[row] = rendered;
                }
            }
        }

        private static void DrawStatus(int cursorX, int cursorY)
        {
            string status = $" Ln {cursorY + 1}, Col {cursorX + 1}";
            string rendered = FitToWidth(status, ConsoleWidth);
            DrawRowIfChanged(rendered, ref previousStatus, StatusRow);
        }

        private static void DrawShortcuts()
        {
            string shortcuts = FitToWidth(
                " ^S Save   ^Q Quit   ^C Line count",
                ConsoleWidth);
            DrawRowIfChanged(shortcuts, ref previousShortcuts, ShortcutsRow);
        }

        private static void DrawRowIfChanged(string rendered, ref string? previous, int row)
        {
            if (rendered == previous)
                return;

            DrawRow(rendered, previous, row);
            previous = rendered;
        }

        private static void DrawRow(string rendered, string? previous, int row)
        {
            int trailingSpaces = (previous?.Length ?? 0) - rendered.Length;
            if (rendered.Length == 0 && trailingSpaces <= 0)
                return;

            Console.SetCursorPosition(0, row);
            Console.Write(rendered);
            if (trailingSpaces > 0)
                Console.Write(new string(' ', trailingSpaces));
        }

        private static string FitToWidth(string text, int maxWidth)
        {
            return text.Length > maxWidth
                ? text.Substring(0, maxWidth)
                : text;
        }
    }
}
