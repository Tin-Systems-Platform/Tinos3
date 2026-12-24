using System.Diagnostics;

namespace Tinos3.Tools.Commands;

internal static class CommandSupport
{
    public static string? FindKernelDirectory(string? projectPath)
    {
        if (!string.IsNullOrWhiteSpace(projectPath))
        {
            var candidate = Path.GetFullPath(projectPath);
            if (File.Exists(Path.Combine(candidate, "Tinos3.csproj"))) return candidate;
            if (File.Exists(Path.Combine(candidate, "Tinos3", "Tinos3.csproj"))) return Path.Combine(candidate, "Tinos3");
            Console.Error.WriteLine($"No Tinos3.csproj found in '{candidate}'.");
            return null;
        }

        for (var directory = new DirectoryInfo(Environment.CurrentDirectory); directory is not null; directory = directory.Parent)
        {
            var project = Path.Combine(directory.FullName, "Tinos3", "Tinos3.csproj");
            if (File.Exists(project)) return Path.GetDirectoryName(project);
            if (File.Exists(Path.Combine(directory.FullName, "Tinos3.csproj"))) return directory.FullName;
        }

        Console.Error.WriteLine("Could not find Tinos3.csproj. Use --project DIR or run bootstrap first.");
        return null;
    }

    public static int RunProcess(string executable, string workingDirectory, params string[] arguments)
    {
        var startInfo = new ProcessStartInfo(executable) { WorkingDirectory = workingDirectory, UseShellExecute = false };
        foreach (var argument in arguments) startInfo.ArgumentList.Add(argument);
        try
        {
            using var process = Process.Start(startInfo);
            if (process is null) return 1;
            process.WaitForExit();
            return process.ExitCode;
        }
        catch (Exception exception) when (exception is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            Console.Error.WriteLine($"Could not start {executable}: {exception.Message}");
            return 1;
        }
    }
}
