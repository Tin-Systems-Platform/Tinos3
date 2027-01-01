using System.Globalization;

namespace Tinos3.Tools.Commands;

internal static class RunCommand
{
    public static int Execute(string[] args)
    {
        if (args.Contains("--help") || args.Contains("-h"))
        {
            Console.WriteLine("Usage: tinos3 run [--project DIR] [-d IMAGE] [--audio] [--forward HOST:GUEST]... [-- COSMOS_RUN_OPTIONS...]");
            return 0;
        }

        string? projectPath = null;
        var cosmosArgs = new List<string>();
        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--project" when i + 1 < args.Length: projectPath = args[++i]; break;
                case "--project": return Error("--project requires a directory.");
                case "--audio": cosmosArgs.AddRange(["--audio", "intel-hda"]); break;
                case "--forward":
                    if (i + 1 >= args.Length || !TryParseForward(args[++i], out var host, out var guest))
                        return Error("Expected --forward HOST:GUEST with valid ports from 1 to 65535.");
                    cosmosArgs.AddRange(["--hostfwd", $"tcp::{host}-:{guest}"]);
                    break;
                case "--arm": cosmosArgs.Add("-a arm64"); break;
                case "-d":
                    if (i + 1 >= args.Length || !File.Exists(args[++i]))
                        return Error("-d requires an existing disk image.");
                    cosmosArgs.AddRange(["-d", args[i]]);
                    break;
                case "--": cosmosArgs.AddRange(args.Skip(i + 1)); i = args.Length; break;
                default: return Error($"Unknown run option: {args[i]}");
            }
        }

        var directory = CommandSupport.FindKernelDirectory(projectPath);
        return directory is null ? 1 : CommandSupport.RunProcess("cosmos", directory, new[] { "run" }.Concat(cosmosArgs).ToArray());
    }

    private static bool TryParseForward(string value, out int host, out int guest)
    {
        host = guest = 0;
        var parts = value.Split(':');
        return parts.Length == 2 &&
            int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out host) && host is >= 1 and <= 65535 &&
            int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out guest) && guest is >= 1 and <= 65535;
    }

    private static int Error(string message) { Console.Error.WriteLine(message); return 2; }
}
