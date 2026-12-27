using Cosmos.Executable.Lua;
using Cosmos.Kernel.HAL.Devices.Storage;
using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.System.FileSystem.Fat;
using Cosmos.Kernel.System.Storage;
using System;
using Tinos.Api.Common.FS.Disk;
using Tinos3.FS.Helpers;

namespace Tinos3.FS.Helpers.Command;

/// <summary>
/// Guided command-line setup for creating a single FAT32 partition or
/// formatting a partition that already exists.
/// </summary>
public sealed class DiskSetup
{
    public void DiskSetupMain()
    {
        Console.WriteLine("Disk Setup");
        Console.WriteLine("This tool can erase disk or partition data.");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Prepare a blank disk and format it as FAT32");
            Console.WriteLine("2. Format an existing partition as FAT32");
            Console.WriteLine("0. Exit");
            Console.Write("Select an option: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    PrepareBlankDisk();
                    break;
                case "2":
                    FormatExistingPartition();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Choose 1, 2, or 0.");
                    break;
            }
        }
    }

    private static void PrepareBlankDisk()
    {
        IBlockDevice? disk = SelectDisk(out int diskIndex);
        if (disk is null)
            return;

        IReadOnlyList<Partition> existingPartitions = StorageManager.GetPartitions(disk);
        if (existingPartitions.Count != 0)
        {
            Console.WriteLine(
                "This setup path only works with a disk that has no partitions. " +
                "Use the existing partition option or fdisk for custom layouts.");
            return;
        }

        Console.Write("Partition table (GPT/MBR): ");
        string? kindText = Console.ReadLine()?.Trim();
        if (!Enum.TryParse(kindText, true, out PartitionTableKind kind) ||
            (kind != PartitionTableKind.GPT && kind != PartitionTableKind.MBR))
        {
            Console.WriteLine("Choose GPT or MBR.");
            return;
        }

        ulong startSector = 2048;
        ulong endReserve = kind == PartitionTableKind.GPT ? 34UL : 1UL;
        if (disk.BlockCount <= startSector + endReserve)
        {
            Console.WriteLine("Disk is too small for the recommended partition layout.");
            return;
        }

        ulong sectorCount = disk.BlockCount - startSector - endReserve;
        Console.WriteLine(
            $"Disk {diskIndex} ({disk.Name}) will be initialized as {kind}; " +
            $"one partition will start at sector {startSector} and use " +
            $"{sectorCount} sectors.");
        Console.Write("This erases existing disk metadata. Continue? (yes/no): ");
        if (!Confirm())
        {
            Console.WriteLine("Disk setup cancelled.");
            return;
        }

        TinosPartManager partitionManager = new();
        if (!partitionManager.InitializePartitionTable(diskIndex, kind))
        {
            Console.WriteLine("Could not initialize the partition table.");
            return;
        }

        if (!partitionManager.CreatePartition(diskIndex, startSector, sectorCount))
        {
            Console.WriteLine("Partition creation failed. The new partition table may be empty.");
            return;
        }

        StorageManager.RescanPartitions(disk);
        IReadOnlyList<Partition> partitions = StorageManager.GetPartitions(disk);
        if (partitions.Count != 1)
        {
            Console.WriteLine(
                $"Expected one new partition but found {partitions.Count}. " +
                "Use fdisk to inspect the disk before formatting.");
            return;
        }

        FormatPartition(partitions[0], diskIndex, 0);
        Console.WriteLine(
            "Reboot the system before using the new partition elsewhere so the OS can " +
            "discover the updated layout.");
    }

    private static void FormatExistingPartition()
    {
        IBlockDevice? disk = SelectDisk(out int diskIndex);
        if (disk is null)
            return;

        IReadOnlyList<Partition> partitions = StorageManager.GetPartitions(disk);
        if (partitions.Count == 0)
        {
            Console.WriteLine("No partitions were found on this disk.");
            return;
        }

        Console.WriteLine($"Partitions on disk {diskIndex}:");
        for (int i = 0; i < partitions.Count; i++)
        {
            ulong sizeBytes = checked(partitions[i].BlockCount * partitions[i].BlockSize);
            Console.WriteLine(
                $"  {i}: {partitions[i].Name}, {partitions[i].BlockCount} blocks, " +
                $"{sizeBytes} bytes");
        }

        Console.Write("Partition index to format: ");
        if (!int.TryParse(Console.ReadLine(), out int partitionIndex) ||
            partitionIndex < 0 ||
            partitionIndex >= partitions.Count)
        {
            Console.WriteLine("Invalid partition index.");
            return;
        }

        FormatPartition(partitions[partitionIndex], diskIndex, partitionIndex);
    }

    private static IBlockDevice? SelectDisk(out int diskIndex)
    {
        diskIndex = -1;
        DiskInfo diskInfo = new();
        int diskCount = diskInfo.GetDiskCount();
        if (diskCount == 0)
        {
            Console.WriteLine("No disks are available.");
            return null;
        }

        Console.WriteLine("Available disks:");
        for (int i = 0; i < diskCount; i++)
        {
            IBlockDevice? availableDisk = StorageManager.GetDevice(i);
            if (availableDisk is null)
                continue;

            Console.WriteLine(
                $"  {i}: {availableDisk.Name}, {diskInfo.GetDiskSize(i)} MB, " +
                diskInfo.GetDiskType(i));
        }

        Console.Write("Disk index: ");
        if (!int.TryParse(Console.ReadLine(), out diskIndex) ||
            diskIndex < 0 ||
            diskIndex >= diskCount)
        {
            Console.WriteLine("Invalid disk index.");
            return null;
        }

        IBlockDevice? disk = StorageManager.GetDevice(diskIndex);
        if (disk is null)
        {
            Console.WriteLine("The selected disk is no longer available.");
            return null;
        }

        return disk;
    }

    private static void FormatPartition(Partition partition, int diskIndex, int partitionIndex)
    {
        Console.WriteLine(
            $"Formatting partition {partitionIndex} on disk {diskIndex} as FAT32 " +
            "will erase its data.");
        Console.Write("Continue? (yes/no): ");
        if (!Confirm())
        {
            Console.WriteLine("Formatting cancelled.");
            return;
        }

        FatFormatOptions options = new()
        {
            Type = FatType.Fat32,
            VolumeLabel = "TINOS3"
        };

        if (VfsManager.TryFormat("fat", partition, options))
        {
            Console.WriteLine("Partition formatted as FAT32.");
        }
        else
        {
            Console.WriteLine(
                "Formatting failed. If the partition is mounted, unmount it first.");
        }
    }

    private static bool Confirm()
    {
        return string.Equals(
            Console.ReadLine()?.Trim(),
            "yes",
            StringComparison.OrdinalIgnoreCase);
    }

    public static int LuaDiskSetupMain(ILuaState lua)
    {
        new DiskSetup().DiskSetupMain();
        return 0;
    }
}
