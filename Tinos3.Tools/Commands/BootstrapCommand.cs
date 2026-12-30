namespace Tinos3.Tools.Commands;

internal static class BootstrapCommand
{
    private const string Upstream = "https://github.com/tin-systems-platform/tinos3.git";
    private const string AuraUI = "https://github.com/Tin-Systems-Platform/Aura.UI.git";

    public static int Execute(string[] args)
    {
        if (args.Contains("--help") || args.Contains("-h"))
        {
            Console.WriteLine("Usage: tinos3 bootstrap [DIRECTORY]");
            Console.WriteLine($"Clones {Upstream} into DIRECTORY (default: ./Tinos3).");
            return 0;
        }

        if (args.Length > 1 || (args.Length == 1 && args[0].StartsWith('-')))
        {
            Console.Error.WriteLine("Usage: tinos3 bootstrap [DIRECTORY]");
            return 2;
        }

        var destination = Path.GetFullPath(args.Length == 1 ? args[0] : "Tinos3");
        if (Directory.Exists(destination) && Directory.EnumerateFileSystemEntries(destination).Any())
        {
            Console.Error.WriteLine($"Destination already exists and is not empty: {destination}");
            return 2;
        }

        if (CommandSupport.RunProcess("git", Environment.CurrentDirectory, "clone", Upstream, destination) != 0)
        {
            return 2;
        }

        return CommandSupport.RunProcess("git", destination, "clone", AuraUI, Path.Combine(destination, "Aura.UI"));
    }
}
