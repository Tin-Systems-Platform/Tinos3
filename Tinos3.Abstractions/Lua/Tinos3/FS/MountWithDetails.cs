using Cosmos.Executable.Lua;
using Cosmos.Kernel.System.FileSystem;
using System;
using System.Collections.Generic;
using System.Text;
using Tinos.Api.Common.FS.Mounting;

namespace Tinos3.Abstractions.Lua.Tinos3.FS
{
    public class MountWithDetails
    {
        public static int MountPartition(ILuaState lua)
        {
            // Get parameters from Lua stack
            int diskIndex = (int)lua.ToInteger(1);
            int partitionIndex = (int)lua.ToInteger(2);
            string mountPoint = lua.ToString(3);
            string name = lua.ToString(4);
            MountFlags flags = (MountFlags)lua.ToInteger(5);

            MountManager.MountPartition(diskIndex, partitionIndex, mountPoint, name, flags);

            return 0; // success
        }

        public static int MountPartRO(ILuaState lua)
        {
            // Get parameters from Lua stack
            int diskIndex = (int)lua.ToInteger(1);
            int partitionIndex = (int)lua.ToInteger(2);
            string mountPoint = lua.ToString(3);
            string name = lua.ToString(4);

            MountManager.MountPartitionWithReadOnlyFlag(diskIndex, partitionIndex, mountPoint, name);
            return 0; // success
        }

        public static int UnmountPartition(ILuaState luaState)
        {
            string mountPoint = luaState.ToString(1);

            MountManager.UnmountPartition(mountPoint);

            return 0; // success
        }

        public static int ListMountedParts(ILuaState lua)
        {
            MountManager.ListMountedPartitions();

            return 0; // success
        }

        public static int MountPartDefFlags(ILuaState lua)
        {
            // Get parameters from Lua stack
            int diskIndex = (int)lua.ToInteger(1);
            int partitionIndex = (int)lua.ToInteger(2);
            string mountPoint = lua.ToString(3);
            string name = lua.ToString(4);

            MountManager.MountPartitionWithDefaultFlags(diskIndex, partitionIndex, mountPoint, name);

            return 0; // success
        }
    }
}
