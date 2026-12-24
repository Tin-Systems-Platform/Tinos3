using System.IO;

namespace Tinos3.Scripts;

public static class ScriptResources
{
    public static byte[] Get(string resourceName)
    {
        using var stream = typeof(ScriptResources).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Resource '{resourceName}' not found.");
        using var memoryStream = new MemoryStream();
        stream.CopyTo(memoryStream);
        return memoryStream.ToArray();
    }
}
