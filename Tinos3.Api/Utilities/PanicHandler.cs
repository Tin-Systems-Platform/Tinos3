using Cosmos.Executable.Lua;
using Cosmos.Kernel.System;
using System;
using System.Runtime.CompilerServices;

namespace Tinos3.Api.Utilities
{
    public static class PanicHandler
    {
        private static bool _handlingException;

        public static void Initialize()
        {
            AppDomain.CurrentDomain.UnhandledException +=
                OnUnhandledException;
        }

        private static void OnUnhandledException(
            object sender,
            UnhandledExceptionEventArgs args)
        {
            string message = args.ExceptionObject is Exception ex
                ? ex.ToString()
                : args.ExceptionObject?.ToString()
                    ?? "Unknown exception";

            ShowPanic(message, "UNKNOWN_ERROR");
        }

        public static void Panic(string message)
        {
            ShowPanic(message, "UNKNOWN_ERROR");
        }

        public static void Panic(Exception ex)
        {
            ShowPanic(ex.ToString(), "DOTNET_EXCEPTION");
        }

        public static void Panic(string message, string errorCode)
        {
            ShowPanic(message, errorCode);
        }

        public static void TestPanic(string message)
        {
            throw new Exception(
                $"[TEST PANIC] Intentional test exception: {message}");
        }

        private static void ShowPanic(string message, string errorCode)
        {
            // Prevent recursive panic rendering.
            if (_handlingException)
                Power.Halt();

            _handlingException = true;

            try
            {
                Console.BackgroundColor = ConsoleColor.Blue;
                Console.ForegroundColor = ConsoleColor.White;
                Console.Clear();

                Console.WriteLine("========================================");
                Console.WriteLine("              TINOS3 PANIC");
                Console.WriteLine("========================================");
                Console.WriteLine();
                Console.WriteLine("An unrecoverable error occurred.");
                Console.WriteLine();
                Console.WriteLine("Error details:");
                Console.WriteLine(message);
                Console.WriteLine("Error code: " + errorCode);
                Console.WriteLine();
                Console.WriteLine("The system has halted.");
                WriteLogFile(message, errorCode);

                bool logSaved = WriteLogFile(message, errorCode);

                Console.WriteLine();

                Console.WriteLine(logSaved
                    ? "Crash report saved to /mnt/crashes/"
                    : "Failed to save crash report.");
            }
            catch
            {
                // If rendering fails, try to halt regardless.
            }

            while (true)
                Power.Halt();
        }



        private static bool WriteLogFile(string exceptionMessage, string errorCode)
        {
            try
            {
                DateTime crashTime = DateTime.Now;
                string timestamp = crashTime.ToString("yyyy-MM-dd-HH-mm-ss");
                string logFilePath = "/mnt/crashes/panic-" + timestamp + ".txt";

                string logMainContent =
                    "========================================\n" +
                    "              TINOS3 PANIC\n" +
                    "========================================\n\n" +
                    "Tinos3 version: " +
                    TVersion.GetTinosVersion() + "\n" +
                    "Crash time: " +
                    crashTime.ToString("yyyy-MM-dd HH:mm:ss") + "\n\n" +
                    "Error details:\n" +
                    exceptionMessage + "\n" +
                    "Error code: " + errorCode + "\n";

                System.IO.Directory.CreateDirectory("/mnt/crashes");
                System.IO.File.WriteAllText(logFilePath, logMainContent);

                return true;
            }
            catch
            {
                return false;
            }
        }

    }
}