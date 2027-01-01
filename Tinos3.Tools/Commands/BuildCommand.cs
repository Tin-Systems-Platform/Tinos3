namespace Tinos3.Tools.Commands;

internal static class BuildCommand
{
    public static int Execute(string[] args)
    {
        if (args.Contains("--help") || args.Contains("-h"))
        {
            Console.WriteLine("Usage: tinos3 build [--project DIR] [-- COSMOS_BUILD_OPTIONS...]");
            return 0;
        }

        string? projectPath = null;
        var cosmosArgs = new List<string>();
        for (var i = 0; i < args.Length; i++)
        {
            if (args[i] == "--project" && i + 1 < args.Length) projectPath = args[++i];
            else if (args[i] == "--") cosmosArgs.AddRange(args.Skip(i + 1));
            else if (args[i] == "--project") return UsageError("--project requires a directory.");
            else return UsageError($"Unknown build option: {args[i]}");
            if (args[i] == "--arm") cosmosArgs.Add("-a arm64");
            if (args[i] == "--") break;
        }

        var directory = CommandSupport.FindKernelDirectory(projectPath);
        return directory is null ? 1 : CommandSupport.RunProcess("cosmos", directory, new[] { "build" }.Concat(cosmosArgs).ToArray());
    }

    private static int UsageError(string message) { Console.Error.WriteLine(message); return 2; }
}
