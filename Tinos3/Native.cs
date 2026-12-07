using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Tinos3
{
    public static partial class Native
    {
        [LibraryImport("*", EntryPoint = "test")]
        public static partial void test();

        [LibraryImport("*", EntryPoint = "get_status_text")]
        public static partial int GetStatusText(Span<byte> buffer);
    }
}
