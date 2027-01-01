using System.Drawing;
using Aura.UI;
using Aura.UI.Components;
using Aura.UI.Desktop;
using Cosmos.Kernel.HAL.Devices.Storage;
using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.System.FileSystem.Fat;
using Cosmos.Kernel.System.Storage;
using Tinos3.FS;
using Tinos3.FS.Helpers;

namespace Tinos3.Graphical.Apps.System.DiskManager;

public sealed class DiskManagerApplication : GraphicalApplication
{
    private const ulong BytesPerMiB = 1024UL * 1024UL;
    private readonly List<int> _diskIndexes = new();
    private readonly List<Partition> _partitions = new();
    private readonly TinosPartManager _partitionManager = new();
    private ListBox _diskList = null!;
    private ListBox _partitionList = null!;
    private Label _selectedDiskSummary = null!;
    private Label _status = null!;
    private TextBox _startSectorBox = null!;
    private TextBox _sizeMiBBox = null!;
    private Button _initializeGptButton = null!;
    private Button _initializeMbrButton = null!;
    private Button _formatButton = null!;
    private PartitionTableKind? _pendingInitialization;
    private int? _pendingInitializationDiskIndex;
    private int? _pendingFormatDiskIndex;
    private int? _pendingFormatPartitionIndex;

    public override string Name => "Disk Manager";
    public override string Description => "Inspect disks and create partitions.";

    protected override ApplicationWindow CreateWindow()
    {
        ApplicationWindow window = CreateCenteredWindow(Name, 760, 560);
        int contentWidth = window.Width - 40;
        int rightX = 286;

        window.AddChild(new Label("Select a disk, inspect its partitions, or create a new partition.", Color.Black, 16, 34));

        _diskList = new ListBox(16, 66, 250, 168);
        _partitionList = new ListBox(16, 330, 250, Math.Max(90, window.Height - 390));
        _selectedDiskSummary = new Label("Select a disk, then choose View disk.", Color.Black, rightX, 66);
        _status = new Label("Ready.", Color.Black, 16, window.Height - 38);

        Button refreshButton = new("Refresh", 16, 242, 84, 30);
        Button viewButton = new("View disk", 108, 242, 92, 30);
        _formatButton = new Button("Format as FAT32", 16, 270, 250, 30);
        _initializeGptButton = new Button("Initialize GPT", rightX, 112, 132, 32);
        _initializeMbrButton = new Button("Initialize MBR", rightX + 142, 112, 132, 32);
        Button createButton = new("Create partition", rightX, 270, 160, 34);

        window.AddChild(new Label("Available disks", Color.Black, 16, 48));
        window.AddChild(_diskList);
        window.AddChild(refreshButton);
        window.AddChild(viewButton);
        window.AddChild(_formatButton);
        window.AddChild(new Label("Partitions", Color.Black, 16, 306));
        window.AddChild(_partitionList);
        window.AddChild(_selectedDiskSummary);
        window.AddChild(new Label("Partition table", Color.Black, rightX, 92));
        window.AddChild(_initializeGptButton);
        window.AddChild(_initializeMbrButton);
        window.AddChild(new Label("New partition", Color.Black, rightX, 166));
        window.AddChild(new Label("Start sector", Color.Black, rightX, 202));
        _startSectorBox = new TextBox(rightX + 112, 198, 132, Gui.Font.Height + 12, "2048");
        window.AddChild(_startSectorBox);
        window.AddChild(new Label("Size (MiB)", Color.Black, rightX, 238));
        _sizeMiBBox = new TextBox(rightX + 112, 234, 132, Gui.Font.Height + 12, "");
        window.AddChild(_sizeMiBBox);
        window.AddChild(createButton);
        window.AddChild(new Label("Initialize only when you intend to write a new partition table. Existing tables are protected.", Color.Black, rightX, 324));
        window.AddChild(new Label("Near-full sizes leave the sectors required for table metadata.", Color.Black, rightX, 350));
        window.AddChild(new Label("After changing a layout, a reboot may be required before other tools use it.", Color.Black, rightX, 376));
        window.AddChild(_status);

        refreshButton.Click = RefreshDisks;
        viewButton.Click = ShowSelectedDisk;
        _diskList.Activated = ShowSelectedDisk;
        _initializeGptButton.Click = () => InitializePartitionTable(PartitionTableKind.GPT);
        _initializeMbrButton.Click = () => InitializePartitionTable(PartitionTableKind.MBR);
        _formatButton.Click = FormatSelectedPartition;
        createButton.Click = CreatePartition;

        RefreshDisks();
        return window;
    }

    private void RefreshDisks()
    {
        _diskIndexes.Clear();
        _partitions.Clear();
        _diskList.ClearItems();
        _partitionList.ClearItems();
        _selectedDiskSummary.Text = "Select a disk, then choose View disk.";
        ResetFormatConfirmation();
        _pendingInitialization = null;
        _pendingInitializationDiskIndex = null;
        ResetInitializationButtons();

        for (int diskIndex = 0; diskIndex < StorageManager.DeviceCount; diskIndex++)
        {
            IBlockDevice? disk = StorageManager.GetDevice(diskIndex);
            if (disk is null)
            {
                continue;
            }

            ulong sizeMiB = checked(disk.BlockCount * disk.BlockSize) / BytesPerMiB;
            _diskIndexes.Add(diskIndex);
            _diskList.AddItem(diskIndex + ": " + disk.Name + " - " + sizeMiB + " MiB");
        }

        _status.Text = _diskIndexes.Count == 0
            ? "No disks are currently available."
            : "Select a disk and choose View disk to inspect its layout.";
    }

    private void ShowSelectedDisk()
    {
        if (!TryGetSelectedDisk(out int diskIndex, out IBlockDevice? disk) || disk is null)
        {
            return;
        }

        _partitionList.ClearItems();
        _partitions.Clear();
        ResetFormatConfirmation();
        string tableType = GetPartitionTableType(disk);
        ulong diskSizeMiB = checked(disk.BlockCount * disk.BlockSize) / BytesPerMiB;
        _selectedDiskSummary.Text = "Disk " + diskIndex + ": " + disk.Name + " | " +
            diskSizeMiB + " MiB | " + tableType;

        IReadOnlyList<Partition> partitions = StorageManager.GetPartitions(disk);
        if (partitions.Count == 0)
        {
            _partitionList.AddItem("No partitions detected");
        }
        else
        {
            for (int i = 0; i < partitions.Count; i++)
            {
                Partition partition = partitions[i];
                _partitions.Add(partition);
                ulong sizeMiB = checked(partition.BlockCount * partition.BlockSize) / BytesPerMiB;
                _partitionList.AddItem(i + ": " + partition.Name + " - " + sizeMiB + " MiB (" +
                    partition.BlockCount + " sectors)");
            }
        }

        _status.Text = partitions.Count + " partition(s) detected. New partitions use the size entered in MiB.";
    }

    private void FormatSelectedPartition()
    {
        if (!TryGetSelectedDisk(out int diskIndex, out IBlockDevice? disk) || disk is null)
        {
            return;
        }

        int partitionIndex = _partitionList.SelectedIndex;
        if (partitionIndex < 0 || partitionIndex >= _partitions.Count)
        {
            ResetFormatConfirmation();
            _status.Text = "Select a partition to format.";
            return;
        }

        if (_pendingFormatDiskIndex != diskIndex || _pendingFormatPartitionIndex != partitionIndex)
        {
            _pendingFormatDiskIndex = diskIndex;
            _pendingFormatPartitionIndex = partitionIndex;
            _formatButton.Text = "Confirm FAT32 format";
            _status.Text = "WARNING: Formatting partition " + partitionIndex + " on disk " +
                diskIndex + " as FAT32 erases all data. Click again to confirm.";
            return;
        }

        ResetFormatConfirmation();
        IReadOnlyList<Partition> currentPartitions = StorageManager.GetPartitions(disk);
        if (partitionIndex >= currentPartitions.Count)
        {
            _status.Text = "The selected partition is no longer available. Refresh the disk list.";
            return;
        }

        FatFormatOptions options = new()
        {
            Type = FatType.Fat32,
            VolumeLabel = "TINOS3"
        };

        if (!VfsManager.TryFormat("fat", currentPartitions[partitionIndex], options))
        {
            _status.Text = "Formatting failed. If the partition is mounted, unmount it first.";
            return;
        }

        ShowSelectedDisk();
        _status.Text = "Partition " + partitionIndex + " formatted as FAT32.";
    }

    private void InitializePartitionTable(PartitionTableKind kind)
    {
        if (!TryGetSelectedDisk(out int diskIndex, out IBlockDevice? disk) || disk is null)
        {
            return;
        }

        if (_pendingInitialization != kind || _pendingInitializationDiskIndex != diskIndex)
        {
            _pendingInitialization = kind;
            _pendingInitializationDiskIndex = diskIndex;
            _initializeGptButton.Text = kind == PartitionTableKind.GPT ? "Confirm GPT" : "Initialize GPT";
            _initializeMbrButton.Text = kind == PartitionTableKind.MBR ? "Confirm MBR" : "Initialize MBR";
            _status.Text = "WARNING: Click " + kind + " again to confirm initializing disk " +
                diskIndex + ". Existing partition tables will not be overwritten.";
            return;
        }

        _pendingInitialization = null;
        _pendingInitializationDiskIndex = null;
        ResetInitializationButtons();

        if (Gpt.IsGpt(disk) || Mbr.IsMbr(disk))
        {
            _status.Text = "This disk already has a partition table. Initialization was not performed.";
            return;
        }

        if (!_partitionManager.InitializePartitionTable(diskIndex, kind))
        {
            _status.Text = "Could not initialize the partition table. Check the disk and try again.";
            return;
        }

        StorageManager.RescanPartitions(disk);
        ShowSelectedDisk();
        _status.Text = kind + " partition table initialized. Set the start sector and size to create a partition.";
    }

    private void CreatePartition()
    {
        if (!TryGetSelectedDisk(out int diskIndex, out IBlockDevice? disk) || disk is null)
        {
            return;
        }

        bool isGpt = Gpt.IsGpt(disk);
        bool isMbr = Mbr.IsMbr(disk);
        if (!isGpt && !isMbr)
        {
            _status.Text = "Initialize a GPT or MBR partition table before creating partitions.";
            return;
        }

        if (!ulong.TryParse(_startSectorBox.Text.Trim(), out ulong startSector) || startSector == 0)
        {
            _status.Text = "Enter a valid start sector greater than zero.";
            return;
        }

        if (!ulong.TryParse(_sizeMiBBox.Text.Trim(), out ulong sizeMiB) || sizeMiB == 0)
        {
            _status.Text = "Enter a partition size in MiB greater than zero.";
            return;
        }

        if (disk.BlockSize == 0 || sizeMiB > ulong.MaxValue / BytesPerMiB)
        {
            _status.Text = "The requested partition size is too large for this disk.";
            return;
        }

        ulong sizeBytes = sizeMiB * BytesPerMiB;
        ulong sectorCount = sizeBytes / disk.BlockSize;
        ulong reservedEnd = isGpt ? 34UL : 1UL;
        ulong minimumStart = isGpt ? 34UL : 1UL;
        if (sectorCount == 0 || startSector < minimumStart || startSector >= disk.BlockCount)
        {
            _status.Text = "The requested sector range is outside the usable area of this disk.";
            return;
        }

        ulong sectorsFromStart = disk.BlockCount - startSector;
        if (reservedEnd >= sectorsFromStart || sectorCount > sectorsFromStart)
        {
            _status.Text = "The requested sector range is outside the usable area of this disk.";
            return;
        }

        ulong maximumUsableSectors = sectorsFromStart - reservedEnd;
        bool reducedToPreserveMetadata = sectorCount > maximumUsableSectors;
        if (reducedToPreserveMetadata)
        {
            sectorCount = maximumUsableSectors;
        }

        if (!_partitionManager.CreatePartition(diskIndex, startSector, sectorCount))
        {
            _status.Text = "Partition creation failed. Check for overlapping partitions or table limits.";
            return;
        }

        StorageManager.RescanPartitions(disk);
        ShowSelectedDisk();
        _status.Text = reducedToPreserveMetadata
            ? "Created partition with " + sectorCount + " sectors; reduced from " + sizeMiB +
                " MiB to preserve partition-table metadata. A reboot may be required to use it elsewhere."
            : "Created partition using " + sizeMiB + " MiB. A reboot may be required to use it elsewhere.";
    }

    private bool TryGetSelectedDisk(out int diskIndex, out IBlockDevice? disk)
    {
        diskIndex = -1;
        disk = null;
        int selectedIndex = _diskList.SelectedIndex;
        if (selectedIndex < 0 || selectedIndex >= _diskIndexes.Count)
        {
            _status.Text = "Select a disk first.";
            return false;
        }

        diskIndex = _diskIndexes[selectedIndex];
        disk = StorageManager.GetDevice(diskIndex);
        if (disk is null)
        {
            _status.Text = "The selected disk is no longer available. Refresh the disk list.";
            return false;
        }

        return true;
    }

    private static string GetPartitionTableType(IBlockDevice disk)
    {
        if (Gpt.IsGpt(disk))
        {
            return "GPT";
        }

        return Mbr.IsMbr(disk) ? "MBR" : "No partition table";
    }

    private void ResetInitializationButtons()
    {
        _initializeGptButton.Text = "Initialize GPT";
        _initializeMbrButton.Text = "Initialize MBR";
    }

    private void ResetFormatConfirmation()
    {
        _pendingFormatDiskIndex = null;
        _pendingFormatPartitionIndex = null;
        _formatButton.Text = "Format as FAT32";
    }
}
