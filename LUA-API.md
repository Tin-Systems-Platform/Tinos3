# Tinos3 Lua API

This reference covers the custom Lua globals registered by Tinos3. The
globals are installed during `SystemInitializer.SysInit`, after the file
system is initialized and before the shell starts. Standard Lua globals,
including `print`, `load`, `pcall`, `io`, and `_VERSION`, are not part of this
reference.

## API index

### System

- [`GetCurrentDateTime`](#getcurrentdatetime)
- [`SetTinosVersion`](#settinosversion)
- [`GetTinosVersion`](#gettinosversion)
- [`Shutdown`](#shutdown)
- [`Reboot`](#reboot)
- [`Halt`](#halt)
- [`ReadLine`](#readline)
- [`Clear`](#clear)

### Application utilities

- [`GetCurrentTime`](#getcurrenttime)
- [`GetCurrentTimeString`](#getcurrenttimestring)
- [`GetCurrentDateString`](#getcurrentdatestring)

### Graphical applications

- [`startx`](#startx)
- [`CreateWindow`](#createwindow)
- [`AddLabel`](#addlabel)
- [`AddButton`](#addbutton)
- [`AddTextBox`](#addtextbox)
- [`GetTextBoxText`](#gettextboxtext)
- [`SetWindowTitle`](#setwindowtitle)
- [`CloseWindow`](#closewindow)
- [`MessageBox`](#messagebox)
- [`OpenFileDialog`](#openfiledialog)

### Disk and partition management

- [`ListPartitions`](#listpartitions)
- [`InitializePartitionTable`](#initializepartitiontable)
- [`CreatePartition`](#createpartition)
- [`DeletePartition`](#deletepartition)
- [`ResizePartition`](#resizepartition)
- [`ListDisks`](#listdisks)
- [`GetDiskCount`](#getdiskcount)
- [`GetDiskInfo`](#getdiskinfo)

### Mount management

- [`MountPartition`](#mountpartition)
- [`MountPartitionReadOnly`](#mountpartitionreadonly)
- [`UnmountPartition`](#unmountpartition)
- [`ListMountedPartitions`](#listmountedpartitions)
- [`MountPartitionDefaultFlags`](#mountpartitiondefaultflags)

### File system and interactive tools

- [`FDiskMain`](#fdiskmain)
- [`ListFiles`](#listfiles)
- [`ReadFile`](#readfile)
- [`CopyFile`](#copyfile)
- [`MakeDirectory`](#makedirectory)
- [`RemoveDirectory`](#removedirectory)
- [`RemoveFile`](#removefile)
- [`MoveFile`](#movefile)
- [`MoveDirectory`](#movedirectory)
- [`RenameFile`](#renamefile)
- [`RenameDirectory`](#renamedirectory)
- [`MakeFile`](#makefile)
- [`NanoMain`](#nanomain)
- [`LoadScript`](#loadscript)

### Networking

- [`Ping`](#ping)
- [`StartServer`](#startserver)
- [`TelnetServer`](#telnetserver)
- [`HTTPGet`](#httpget)
- [`HTTPDownload`](#httpdownload)

## System API

### `GetCurrentDateTime`

```lua
dateTime = GetCurrentDateTime()
```

Returns the current local system time as a string formatted
`yyyy-MM-dd HH:mm:ss`.

- **Returns:** one string.
- **Side effects:** reads `DateTime.Now`.

### `SetTinosVersion`

```lua
result = SetTinosVersion(version)
```

Stores `version` as the process-wide Tinos version returned by
`GetTinosVersion`. The wrapper reads its argument from Lua stack index `-1`.

- **Parameters:** `version` — value converted by the Lua runtime to a string.
- **Returns:** the wrapper reports one return value, but it does not push a
  value. The resulting Lua value is therefore runtime-dependent and should not
  be used.
- **Side effects:** changes the process-wide version string.

### `GetTinosVersion`

```lua
version = GetTinosVersion()
```

Returns the current Tinos version string. The initial value is
`Tinos3 0.2.0 The Rewritten Tinos3`; system initialization later replaces it
with `Tinos3 0.2.0 the Rewritten Tinos3 beta 1`.

- **Returns:** one string.

### `Shutdown`

```lua
Shutdown()
```

Requests a system shutdown through the Cosmos power API.

- **Returns:** no values.
- **Side effects:** initiates system shutdown.

### `Reboot`

```lua
Reboot()
```

Requests a system reboot through the Cosmos power API.

- **Returns:** no values.
- **Side effects:** initiates system reboot.

### `Halt`

```lua
Halt()
```

Requests a full halt through the Cosmos power API.

- **Returns:** no values.
- **Side effects:** halts the system.

### `ReadLine`

```lua
line = ReadLine()
```

Reads one line from the console.

- **Returns:** one string containing the line, or the Lua runtime's
  representation of a `null` console result. The exact null conversion is not
  verified from the available Lua runtime source.
- **Side effects:** blocks waiting for console input.

### `Clear`

```lua
Clear()
```

Clears the console.

- **Returns:** no values.
- **Side effects:** calls `Console.Clear`.

## Application utilities

These functions are registered for Lua consumer applications. They expose the
clock utilities from `Tinos3.Api` and return strings so scripts do not depend
on the Lua runtime's handling of .NET `DateTime` values.

### `GetCurrentTime` (application utility)

```lua
dateTime = GetCurrentTime()
```

Returns the current local system date and time as `yyyy-MM-dd HH:mm:ss`.

- **Returns:** one string.
- **Side effects:** reads the system clock.

### `GetCurrentTimeString`

```lua
time = GetCurrentTimeString()
```

Returns the current local time as `HH:mm:ss`.

- **Returns:** one string.
- **Side effects:** reads the system clock.

### `GetCurrentDateString`

```lua
date = GetCurrentDateString()
```

Returns the current local date as `yyyy-MM-dd`.

- **Returns:** one string.
- **Side effects:** reads the system clock.

## Graphical applications

The GUI function globals are registered before the desktop starts. Call
`startx` with the name of a global Lua startup function. Tinos3 initializes an
empty desktop, calls that function so it can create windows and widgets, then
enters the GUI render loop. Window and widget functions require this startup
callback because they return an error until the desktop is initialized. The
desktop exits when Escape is pressed.

Window IDs are integers returned by `CreateWindow`. Button coordinates and
label coordinates are relative to the window's full canvas, whose top edge
includes the title bar (30 pixels high).

```lua
function on_greet()
    print("Hello from the GUI")
end

function initialize_app()
    local windowId = CreateWindow("Lua app", 80, 80, 320, 180)
    AddLabel(windowId, 20, 50, "This window was created from Lua")
    AddButton(windowId, 20, 90, 180, 40, "Greet", "on_greet")
local inputId = AddTextBox(windowId, 20, 135, 220, 32, "Lua")
local currentText = GetTextBoxText(windowId, inputId)
MessageBox("Welcome", "Current text: " .. currentText, "information")
OpenFileDialog("on_file_selected")
end

function on_file_selected(path)
    MessageBox("Selected file", path)
end

startx("initialize_app")
```

### `startx`

```lua
startx("initialize_app")
```

Starts the graphical desktop and calls the named global Lua function once
after GUI initialization. Omit the argument to start the built-in demo desktop.

- **Parameters:** optional `startupCallbackName` — name of a global Lua
  function, without parentheses.
- **Returns:** no values on success; a `nil, errorMessage` pair if the argument
  is not a string.
- **Side effects:** initializes graphics, invokes the startup function, and
  blocks in the desktop loop until Escape is pressed.

### `CreateWindow`

```lua
windowId, errorMessage = CreateWindow(title, x, y, width, height)
```

Creates and activates a window with a title bar and close button. The
coordinates are screen coordinates. Width and height must be positive.

- **Returns:** the new integer window ID, or `nil, errorMessage` on failure.

### `AddLabel`

```lua
success, errorMessage = AddLabel(windowId, x, y, text)
```

Adds a black text label to a Lua-created window. Coordinates are relative to
the window canvas; use a `y` coordinate of at least 30 to place text below the
title bar.

- **Returns:** `true` on success, or `nil, errorMessage` for an invalid window
  or arguments.

### `AddButton`

```lua
success, errorMessage = AddButton(
    windowId, x, y, width, height, text, callbackName
)
```

Adds a button to a Lua-created window. `callbackName` is the name of a global
Lua function, without parentheses. The function runs when the user presses and
releases the mouse button over the widget. It receives no arguments. Callback
errors are printed to the console.

- **Returns:** `true` on success, or `nil, errorMessage` for invalid arguments
  or an unknown window ID.

### `AddTextBox`

```lua
textBoxId, errorMessage = AddTextBox(
    windowId, x, y, width, height, [initialText]
)
```

Adds a keyboard-editable text box to a Lua-created window. Text boxes receive
keyboard input while their window is active and they have focus. The initial
text is optional and is truncated to the visible capacity of the box.

- **Returns:** a one-based text box ID local to that window, or `nil,
  errorMessage` for invalid arguments or a non-Lua window.

### `GetTextBoxText`

```lua
text, errorMessage = GetTextBoxText(windowId, textBoxId)
```

Returns the current text in a text box created with `AddTextBox`.

- **Returns:** one string, or `nil, errorMessage` if the window or text box ID
  is invalid.

### `SetWindowTitle`

```lua
success, errorMessage = SetWindowTitle(windowId, title)
```

Changes the title of a Lua-created window.

- **Returns:** `true` on success, or `nil, errorMessage` for invalid arguments
  or an unknown window ID.

### `CloseWindow`

```lua
success, errorMessage = CloseWindow(windowId)
```

Closes and removes a Lua-created window.

- **Returns:** `true` on success, or `nil, errorMessage` for an invalid or
  unknown window ID.

### `MessageBox`

```lua
windowId, errorMessage = MessageBox(title, message, [type])
```

Opens a message window with an OK button. The optional type is
`"information"` (default, or `"info"`), `"warning"`, or `"error"`; matching is
case-insensitive. The returned window ID can be passed to `CloseWindow`.

- **Returns:** the message window ID, or `nil, errorMessage` if the desktop is
  not running or the arguments are invalid.

### `OpenFileDialog`

```lua
windowId, errorMessage = OpenFileDialog(callbackName)
```

Opens a file dialog. When the user selects a file and presses Open, the named
global Lua callback is invoked with the selected path as its only argument.
Canceling or closing the dialog does not call the callback. The callback can
open a message box or update another GUI window.

- **Parameters:** `callbackName` — nonempty name of a global Lua function,
  without parentheses.
- **Returns:** the dialog window ID, or `nil, errorMessage` if the desktop is
  not running or the callback name is invalid.

## Disk and partition management

Disk indexes are zero-based. Partition sector arguments are converted from Lua
values to strings and then parsed as unsigned decimal integers by the
wrappers.

### `ListPartitions`

```lua
ListPartitions(diskIndex)
```

Prints the detected partition-table kind and partition count for the selected
disk. It prints a message for an invalid disk, a missing disk, or an
unrecognized partition table.

- **Parameters:** `diskIndex` — integer disk index.
- **Returns:** no values. The wrapper returns a zero count and prints results
  to the console; it does not return a Lua table despite the implementation
  TODO.
- **Side effects:** reads disk metadata and prints to the console.

### `InitializePartitionTable`

```lua
success = InitializePartitionTable(diskIndex, kind)
```

Initializes a disk that does not already have a recognized partition table.

- **Parameters:**
  - `diskIndex` — integer disk index.
  - `kind` — `"GPT"` or `"MBR"`, case-insensitive.
- **Returns:** one boolean. Invalid kinds and failed initialization return
  `false`; successful initialization returns `true`.
- **Side effects:** writes partition-table metadata and rescans partitions.

### `CreatePartition`

```lua
success = CreatePartition(diskIndex, startSector, sectorCount)
```

Creates a basic-data partition at the requested sector range.

- **Parameters:**
  - `diskIndex` — integer disk index.
  - `startSector` — positive unsigned integer accepted as a decimal string.
  - `sectorCount` — positive unsigned integer accepted as a decimal string.
- **Returns:** one boolean. Invalid arguments or a failed operation return
  `false`.
- **Side effects:** writes partition metadata and rescans partitions.
- **Limitations:** the requested range must be inside the disk, non-overlapping,
  and valid for its partition-table format.

### `DeletePartition`

```lua
success = DeletePartition(diskIndex, startSector, sectorCount)
```

Deletes the partition identified by its starting sector and sector count.

- **Parameters:** the same `diskIndex`, `startSector`, and `sectorCount`
  constraints as [`CreatePartition`](#createpartition).
- **Returns:** one boolean. Invalid arguments or a failed operation return
  `false`.
- **Side effects:** deletes partition metadata and rescans partitions.

### `ResizePartition`

```lua
success = ResizePartition(
    diskIndex, startSector, oldSectorCount, newSectorCount
)
```

Resizes a partition identified by its current start and size.

- **Parameters:**
  - `diskIndex` — integer disk index.
  - `startSector` — positive unsigned integer accepted as a decimal string.
  - `oldSectorCount` — positive unsigned integer accepted as a decimal string.
  - `newSectorCount` — positive unsigned integer accepted as a decimal string.
- **Returns:** one boolean. Invalid arguments or a failed operation return
  `false`.
- **Side effects:** updates partition metadata and rescans partitions.
- **Limitations:** both the existing and new ranges must fit within the disk.

### `ListDisks`

```lua
result = ListDisks()
```

Prints each detected disk's index, name, block count, block size, capacity,
and detected partition-table type.

- **Returns:** the wrapper reports one return value but does not push one.
  Do not use the result; the intended observable behavior is console output.
- **Side effects:** enumerates storage devices and updates the internal disk
  manager used by [`GetDiskCount`](#getdiskcount).
- **Limitations:** the exact Lua value left on the stack by the mismatched
  return count is not verified from the Lua runtime implementation.

### `GetDiskCount`

```lua
count = GetDiskCount()
```

Returns the disk count as a string prefixed with `"Disk Count: "`.

- **Returns:** one string, for example `"Disk Count: 2"`.
- **Prerequisite:** call [`ListDisks`](#listdisks) first to initialize the
  internal disk-manager field. The behavior before that call is not verified
  and may fail because the field is initially unset.

### `GetDiskInfo`

```lua
GetDiskInfo(diskIndex)
```

Builds disk information containing the zero-based disk index, size in MB,
disk type, and disk count, and attempts to return it as a string.

- **Parameters:** `diskIndex` — integer disk index.
- **Returns:** the implementation pushes a formatted string but returns a Lua
  result count of zero, so the Lua-facing result is not guaranteed. The
  expected text format is
  `"Disk Index: 0, Disk Size: 512 MB, Disk Type: ... , Disk Count: 1"`.
- **Side effects:** reads disk metadata.

## Mount management

Mount indexes are zero-based. These wrappers perform no Lua-side validation and
depend on the mounted-filesystem manager for success or failure reporting.

### `MountPartition`

```lua
MountPartition(diskIndex, partitionIndex, mountPoint, name, flags)
```

Mounts a partition with explicit mount flags.

- **Parameters:** `diskIndex` — disk index; `partitionIndex` — partition index;
  `mountPoint` — mount path; `name` — mount name; `flags` — integer mount flags.
- **Returns:** no values.

### `MountPartitionReadOnly`

```lua
MountPartitionReadOnly(diskIndex, partitionIndex, mountPoint, name)
```

Mounts a partition with the read-only mount flag.

- **Parameters:** `diskIndex`, `partitionIndex`, `mountPoint`, and `name` as in
  [`MountPartition`](#mountpartition).
- **Returns:** no values.

### `UnmountPartition`

```lua
UnmountPartition(mountPoint)
```

Unmounts the partition associated with `mountPoint`.

- **Parameters:** `mountPoint` — mounted path.
- **Returns:** no values.

### `ListMountedPartitions`

```lua
ListMountedPartitions()
```

Lists mounted partitions through the mount manager.

- **Returns:** no values; output is console-based.

### `MountPartitionDefaultFlags`

```lua
MountPartitionDefaultFlags(diskIndex, partitionIndex, mountPoint, name)
```

Mounts a partition using the mount manager's default flags.

- **Parameters:** `diskIndex`, `partitionIndex`, `mountPoint`, and `name` as in
  [`MountPartition`](#mountpartition).
- **Returns:** no values.

## File system and interactive tools

Relative paths are resolved below `/mnt`. Absolute paths are used as rooted
paths. File-system commands print status and error messages to the console and
do not return success values unless noted below.

### `FDiskMain`

```lua
FDiskMain()
```

Starts the interactive FDisk console. It accepts commands for creating,
deleting, listing, initializing, resizing, and formatting partitions.

- **Returns:** no values.
- **Side effects:** blocks until the FDisk console exits and may modify disk
  partition metadata.

### `ListFiles`

```lua
ListFiles(path, hasColor)
```

Lists directory and file names in `path`. Directories are printed before files.

- **Parameters:**
  - `path` — directory path. A blank path is treated as `"."`.
  - `hasColor` — boolean controlling directory/file console coloring.
- **Returns:** no values.
- **Errors:** missing directories and listing failures are printed to the
  console.

### `ReadFile`

```lua
ReadFile(path)
```

Prints the complete text contents of a file without adding a terminating
newline.

- **Parameters:** `path` — file path.
- **Returns:** no values.
- **Errors:** blank paths, missing files, and read failures are printed to the
  console.

### `CopyFile`

```lua
CopyFile(sourcePath, destinationPath, overwrite)
```

Copies a file to a destination.

- **Parameters:**
  - `sourcePath` — source file path.
  - `destinationPath` — destination file path.
  - `overwrite` — boolean passed to the underlying copy operation.
- **Returns:** no values.
- **Errors:** invalid paths, missing sources, and copy failures are printed to
  the console.

### `MakeDirectory`

```lua
MakeDirectory(path)
```

Creates a directory, including missing parent directories.

- **Parameters:** `path` — directory path.
- **Returns:** no values.
- **Errors:** blank paths and creation failures are printed to the console.

### `RemoveDirectory`

```lua
RemoveDirectory(path)
```

Deletes a directory recursively.

- **Parameters:** `path` — directory path.
- **Returns:** no values.
- **Errors:** blank paths and deletion failures are printed to the console.

### `RemoveFile`

```lua
RemoveFile(path)
```

Deletes a file.

- **Parameters:** `path` — file path.
- **Returns:** no values.
- **Errors:** blank paths and deletion failures are printed to the console.
  The underlying delete operation does not explicitly report a missing file.

### `MoveFile`

```lua
MoveFile(sourcePath, destinationPath)
```

Moves a file to a destination path.

- **Parameters:** `sourcePath` and `destinationPath` — file paths.
- **Returns:** no values.
- **Errors:** blank paths, missing sources, and move failures are printed to
  the console.

### `MoveDirectory`

```lua
MoveDirectory(sourcePath, destinationPath)
```

Moves a directory to a destination path.

- **Parameters:** `sourcePath` and `destinationPath` — directory paths.
- **Returns:** no values.
- **Errors:** blank paths, missing sources, and move failures are printed to
  the console.

### `RenameFile`

```lua
RenameFile(path, newName)
```

Renames a file within its current parent directory.

- **Parameters:**
  - `path` — existing file path.
  - `newName` — new name, not a destination path.
- **Returns:** no values.
- **Errors:** blank arguments, missing sources, and rename failures are
  printed to the console.

### `RenameDirectory`

```lua
RenameDirectory(path, newName)
```

Renames a directory within its current parent directory.

- **Parameters:**
  - `path` — existing directory path.
  - `newName` — new name, not a destination path.
- **Returns:** no values.
- **Errors:** blank arguments, missing sources, and rename failures are
  printed to the console.

### `MakeFile`

```lua
MakeFile(path)
```

Creates an empty file, replacing/truncating an existing file according to the
underlying `File.Create` behavior.

- **Parameters:** `path` — file path.
- **Returns:** no values.
- **Errors:** blank paths and creation failures are printed to the console.

### `NanoMain`

```lua
NanoMain(path)
```

Starts the interactive Nano clone for `path`. Escape or Ctrl+Q exits; Ctrl+S
saves and Ctrl+C displays the line count.

- **Parameters:** `path` — file path. A blank path is internally replaced by
  `"default.txt"`, but the wrapper returns immediately instead of launching
  Nano in that case.
- **Returns:** no values.
- **Side effects:** blocks for interactive editing and can write file contents.

### `LoadScript`

```lua
source, errorMessage = LoadScript(path)
```

Reads a script file and returns its source text.

- **Parameters:** `path` — script file path.
- **Returns:**
  - On success: one string containing the file contents.
  - For a blank path, missing file, or read exception: `nil` followed by one
    error string.
- **Errors:** error strings include `"No file specified."`, a missing-file
  message, or an exception message prefixed with `"Unable to read file ..."`.
- **Side effects:** reads the resolved file; it does not execute the script.

## Networking

### `Ping`

```lua
Ping(hostname)
```

Pings an IPv4 host four times using a one-second receive timeout per packet.
The wrapper resolves host names through DNS and prints the request, reply,
statistics, and error output to the console.

- **Parameters:** `hostname` — IPv4 address or resolvable host name.
- **Returns:** no values.
- **Limitations:** IPv6 destinations are rejected; resolution and network
  failures are printed rather than returned to Lua.

### `StartServer`

```lua
StartServer(path, port)
```

Starts the Tinos3 HTTP server for the supplied content path on `port`.

- **Parameters:** `path` — server content path; `port` — numeric TCP port.
- **Returns:** no values.
- **Side effects:** starts a server and keeps it in the process-wide server
  registry. A port already used by Tinos3 or a startup exception is reported
  on the console.

### `TelnetServer`

```lua
TelnetServer(port)
```

Starts a Telnet server on `port`. Incoming sessions create a Lua interpreter
and execute the bundled Telnet shell script.

- **Parameters:** `port` — numeric port convertable to an unsigned 16-bit
  port.
- **Returns:** no values on success. Invalid arguments cause a Lua error with
  `"Usage: TelnetServer(port)"`.
- **Side effects:** starts a network server and creates a restricted API set
  for each Telnet shell interpreter.

### `HTTPGet`

```lua
body, errorMessage = HTTPGet(url)
```

Performs an HTTP GET and returns the successful response body.

- **Parameters:** `url` — nonblank HTTP or HTTPS URL.
- **Returns:** one body string on success. On invalid input or failure, returns
  `nil` and an error string.
- **Behavior:** follows up to five HTTP redirects. Status codes outside 200-299
  are failures.
- **Side effects:** performs network I/O.

### `HTTPDownload`

```lua
success, errorMessage = HTTPDownload(url, path, [username], [password])
```

Downloads a GET response body to a destination file.

- **Parameters:**
  - `url` — nonblank HTTP or HTTPS URL.
  - `path` — destination path resolved by the file-system path helper.
  - `username` and `password` — optional Basic Authentication credentials.
    Credentials are sent only to the original URL's scheme, host, and port.
- **Returns:** `true` on success. On invalid input or failure, returns `false`
  and an error string.
- **Behavior:** follows up to five redirects and rejects non-2xx status codes.
- **Side effects:** writes a file and performs network I/O.

## Telnet availability

Telnet interpreter instances register only a restricted subset: `Ping`,
`StartServer`, `TelnetServer`, the four system functions `GetCurrentDateTime`,
`SetTinosVersion`, `GetTinosVersion`, and `ReadLine`, and all filesystem globals.
They do not register application utilities, graphical APIs, `Shutdown`,
`Reboot`, `Halt`, `Clear`, `HTTPGet`, or `HTTPDownload`.

## Coverage and unresolved issues

The registration chain was traced from
[`SystemInitializer`](Tinos3/SystemInitializer.cs) through
[`Tinos3Lua`](Tinos3.Abstractions/Lua/Tinos3/Tinos3Lua.cs),
[`RegisterFSApi`](Tinos3.Abstractions/Lua/Tinos3/Registers/RegisterFSApi.cs),
and [`RegisterHelper`](Tinos3.Abstractions/Lua/Tinos3/Helpers/RegisterHelper.cs)
to each delegate implementation.

- **Verified custom globals in the normal interpreter:** 52.
- **Documented custom globals:** 52.
- **Undocumented registered globals:** 0.
- **Missing registration paths:** none found in the inspected source.
- **Unverified or problematic behavior:**
  - `SetTinosVersion` reports one return value but pushes none.
  - `ListDisks` reports one return value but pushes none.
  - `GetDiskCount` depends on the private disk-manager field initialized by
    `ListDisks`; behavior before initialization needs maintainer confirmation.
  - Lua conversion behavior for `null` returned by `Console.ReadLine` and for
    invalid argument types depends on the external Cosmos Lua runtime and was
    not verified from this repository.
  - `ListPartitions` intentionally prints only a summary; its source contains
    a TODO for returning partition data as a Lua table.
  - `GetDiskInfo` pushes a formatted string but declares zero return values;
    its Lua behavior should be corrected or verified as a maintainer review item.
  - File-system path normalization uses host-style `Path` behavior after
    mapping relative paths under `/mnt`; platform-specific path edge cases
    need runtime verification.

The reference describes the current implementation, including these
limitations. The return-count mismatches and the `GetDiskCount` initialization
dependency should be reviewed before treating those APIs as stable contracts.

## Note!

This documentation was initially generated by GitHub Copilot and reviewed by [@randomusert](https://github.com/randomusert).
Expanded by Codex, reviewed by [@randomusert](https://github.com/randomusert).
