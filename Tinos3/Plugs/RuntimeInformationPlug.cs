using Cosmos.Build.API.Attributes;
using System.Runtime.InteropServices;

namespace Tinos3.Plugs;

[Plug(typeof(RuntimeInformation))]
public static class RuntimeInformationPlug
{
    [PlugMember("get_OSArchitecture")]
    public static Architecture GetOSArchitecture()
    {
#if ARCH_X64
        return Architecture.X64;
#elif ARCH_ARM64
        return Architecture.Arm64;
#else
        return Architecture.Unknown;
#endif
    }
}
