using Tinos3.Tools.Commands;

namespace Tinos3.Tools;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length == 0 || args[0] is "--help" or "-h" or "help")
        {
            Help.Print();
            return 0;
        }

        var commandArgs = args[1..];
        return args[0] switch
        {
            "bootstrap" => BootstrapCommand.Execute(commandArgs),
            "build" => BuildCommand.Execute(commandArgs),
            "run" => RunCommand.Execute(commandArgs),
            _ => Help.UnknownCommand(args[0])
        };
    }
}

internal static class Help
{
    public static void Print()
    {
        Console.WriteLine("tinos3 - bootstrap, build, and run Tinos3.");
        Console.WriteLine();
        Console.WriteLine("Usage: tinos3 <command> [arguments] [options]");
        Console.WriteLine();
        Console.WriteLine("Commands:");
        Console.WriteLine("  bootstrap [DIRECTORY]  Clone the upstream Tinos3 repository and its dependencies.");
        Console.WriteLine("  build [--project DIR]  Build the OS with 'cosmos build'.");
        Console.WriteLine("  run [--project DIR]    Run the OS with 'cosmos run'.");
        Console.WriteLine();
        Console.WriteLine("Run 'tinos3 <command> --help' for command options.");
    }

    public static int UnknownCommand(string command)
    {
        Console.Error.WriteLine($"Unknown command: {command}");
        Print();
        return 2;
    }
}
