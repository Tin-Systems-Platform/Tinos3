# Tinos3 Lua API

This reference covers the custom Lua globals registered by Tinos3. The system
interpreter receives its globals during `SystemInitializer.SysInit`, after the
file system is initialized and before the shell starts. The graphical globals
are also registered in each Lua interpreter created to run a desktop app.
Standard Lua globals, including `print`, `load`, `pcall`, `io`, and `_VERSION`,
are not part of this reference.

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
- [`SetTextBoxText`](#settextboxtext)
- [`SetWindowTitle`](#setwindowtitle)
- [`SetWindowCloseCallback`](#setwindowclosecallback)
- [`CloseWindow`](#closewindow)
- [`MessageBox`](#messagebox)
- [`OpenFileDialog`](#openfiledialog)
- [`TinosApp` framework](#tinosapp-framework)
  - [`TinosApp.new`](#tinosappnew)
  - [`TinosApp.run`](#tinosapprun)
  - [App window methods](#app-window-methods)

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

The system interpreter is registered with the custom API during startup. The
desktop's Run command and File Explorer register the same API in each interpreter
they create for a `.lua` app. The graphical desktop and Aura.UI are initialized
before these scripts launch. `startx` calls an app's named startup function; it
does not initialize or own the desktop render loop. Scripts can create windows
directly or use the higher-level `TinosApp` framework. Window IDs are integers
local to the Lua interpreter that created them. Widget coordinates are relative
to the window; use a `y` coordinate below the title bar (normally 32 or greater)
for content.

The framework is loaded automatically in graphical interpreters and wraps the
primitive GUI globals with app/window objects, function callbacks, text-box
handles, and cleanup when the app window closes. The example below is also
available as `Tinos3/isoFiles/examples/guiExample.lua`.

```lua
local app = TinosApp.run({
    title = "Lua App Framework Example",
    x = 80, y = 80, width = 460, height = 330
}, function(app)
    app:label("Enter your name:", 20, 48)
    local name = app:textbox(20, 76, 400, 32, "")
    app:button("Greet", 20, 120, 120, 38, function(currentApp)
        local value = name:getText()
        if value == "" then value = "Lua user" end
        currentApp:messageBox("Greeting", "Hello, " .. value .. "!", "information")
    end)
end)
```

The primitive GUI functions that can fail return `nil` and an error message;
framework methods instead raise a Lua error with that message. Successful
primitive calls return the values described below. Window coordinates are clamped
so the window remains on-screen. Window dimensions must be positive and fit both
the screen and Aura.UI's 999-pixel component size limit.

### `startx`

```lua
success, errorMessage = startx(callbackName)
```

Calls the named global Lua function immediately in the same interpreter. It is
intended as an app entry point after the desktop has launched the script.

- **Parameters:** `callbackName` — a global function name without parentheses;
  names must use ASCII letters, digits, or underscores and cannot start with a
  digit.
- **Returns:** `true` on success, or `nil, errorMessage` if the name is invalid,
  the desktop is unavailable, or the callback raises an error.
- **Side effects:** runs the startup callback. It does not initialize or block
  the graphical desktop.

### `CreateWindow`

```lua
windowId, errorMessage = CreateWindow(title, x, y, width, height)
```

Creates and shows a movable window with a title bar, close button, and a
screen-clamped position. The dimensions must be positive and no larger than the
screen or Aura.UI's 999-pixel component limit.

- **Returns:** an integer window ID, or `nil, errorMessage` if the desktop is
  unavailable or dimensions are invalid.

### `AddLabel`

```lua
success, errorMessage = AddLabel(windowId, x, y, text)
```

Adds a black label to a Lua-created window. Coordinates are relative to the
window; the title bar occupies the top of the window, so place content at about
`y = 32` or greater.

- **Returns:** `true`, or `nil, errorMessage` for an invalid window ID or
  integer coordinates.

### `AddButton`

```lua
success, errorMessage = AddButton(
    windowId, x, y, width, height, text, callbackName
)
```

Adds a button. `callbackName` must be a global Lua function name without
parentheses, using only ASCII letters, digits, and underscores and not starting
with a digit. The callback runs on a mouse click and receives no arguments;
callback errors are printed to the console.

- **Returns:** `true`, or `nil, errorMessage` for an invalid callback name,
  unknown window ID, or dimensions outside 1–999 pixels.

### `AddTextBox`

```lua
textBoxId, errorMessage = AddTextBox(
    windowId, x, y, width, height, [initialText]
)
```

Adds a single-line editable text box. Keyboard input goes to the focused control
in the active window. `initialText` defaults to the empty string; text can be
longer than the visible area and the control scrolls to the cursor.

- **Returns:** a one-based integer ID local to that window, or `nil,
  errorMessage` for an unknown window ID or dimensions outside 1–999 pixels.

### `GetTextBoxText`

```lua
text, errorMessage = GetTextBoxText(windowId, textBoxId)
```

Returns the current text of a text box created by `AddTextBox`.

- **Returns:** one string, or `nil, errorMessage` if either ID is unknown.

### `SetTextBoxText`

```lua
success, errorMessage = SetTextBoxText(windowId, textBoxId, text)
```

Replaces a text box's contents and marks the control for redraw.

- **Returns:** `true`, or `nil, errorMessage` if either ID is unknown or the IDs
  are not integers.

### `SetWindowTitle`

```lua
success, errorMessage = SetWindowTitle(windowId, title)
```

Changes a Lua-created window's title.

- **Returns:** `true`, or `nil, errorMessage` for an unknown window ID.

### `SetWindowCloseCallback`

```lua
success, errorMessage = SetWindowCloseCallback(windowId, callbackName)
```

Sets the named global Lua function to call after the window is disposed, whether
it is closed by the title-bar control or by `CloseWindow`. The callback receives
no arguments. Pass an empty string (or `nil`) to remove the callback.

- **Returns:** `true`, or `nil, errorMessage` for an invalid window ID or
  callback name. Callback names use the same ASCII identifier rules as
  `AddButton`.
- **Failure behavior:** callback errors are printed to the console and do not
  undo the window close.

### `CloseWindow`

```lua
success, errorMessage = CloseWindow(windowId)
```

Disposes and removes a Lua-created window. The window's ID is no longer valid;
any registered close callback runs after disposal.

- **Returns:** `true`, or `nil, errorMessage` for an unknown window ID.

### `MessageBox`

```lua
windowId, errorMessage = MessageBox(title, message, [type])
```

Opens a message window with an OK button. The optional type is
`"information"` (default, or `"info"`), `"warning"`, or `"error"`; matching is
case-insensitive and selects the message text color. The returned window ID can
be passed to `CloseWindow`.

- **Returns:** an integer window ID, or `nil, errorMessage` if the desktop is
  unavailable, the screen is too small, or the type is unsupported.

### `OpenFileDialog`

```lua
windowId, errorMessage = OpenFileDialog(callbackName)
```

Opens a file browser starting at `/`. Type or navigate to a directory, select a
file, and press Open (or activate the selected file) to call the named global
Lua callback with the selected path as its only argument. Selecting a directory
navigates into it; Up moves to its parent. Cancel and the window close button do
not call the callback. Callback errors are printed to the console.

- **Parameters:** `callbackName` — a global function name without parentheses,
  using only ASCII letters, digits, or underscores and not starting with a
  digit.
- **Returns:** an integer dialog window ID, or `nil, errorMessage` if the name
  is invalid, the desktop is unavailable, or the screen is too small.

## `TinosApp` framework

`TinosApp` is a Lua table installed automatically in graphical interpreters. It
provides a small object-oriented layer over the GUI globals; it does not replace
or remove those lower-level functions. Calls that fail raise a Lua error with the
underlying API's error message. Callbacks are ordinary Lua functions and receive
the app object as their first argument. Framework callbacks are exposed to the
native GUI by generated global names and are cleared when the app window closes.

### `TinosApp.new`

```lua
app = TinosApp.new(options)
```

Creates and displays a window. `options` is a table with `title` (default
`"Tinos app"`), `x` and `y` (default `40`), and `width` and `height` (default
`420` by `300`). Dimensions are subject to `CreateWindow` limits.

### `TinosApp.run`

```lua
app = TinosApp.run(options, build)
```

Creates the app and calls `build(app)` synchronously. Returns the app object
when the builder completes. If building raises an error, the window is closed and
the error is re-raised.

### App window methods

- `app:label(text, x, y)` adds a label and returns the app for chaining.
- `app:textbox(x, y, width, height, [initialText])` adds a text box and returns
  a text-box handle. `box:getText()` reads the current value and
  `box:setText(text)` replaces it; both fail if the app window has closed.
- `app:button(text, x, y, width, height, callback)` adds a button. `callback`
  receives the app object when clicked.
- `app:setTitle(title)` changes the window title and returns the app.
- `app:onClose(callback)` registers a callback that receives the app object
  after the window closes. Closing also clears all framework callback globals.
- `app:messageBox(title, message, [type])` opens a message window and returns its
  window ID.
- `app:openFileDialog(callback)` opens the file browser; `callback` receives
  the app object and selected path. Canceling does not call it. The dialog is a
  separate window and is not automatically closed with the app.
- `app:close()` closes the app window. Calling window methods after closure
  raises an error.

A minimal script can therefore build its whole application without global
callback function declarations:

```lua
TinosApp.run({ title = "Hello", width = 360, height = 220 }, function(app)
    app:label("Your name:", 20, 48)
    local name = app:textbox(20, 76, 300, 32, "")
    app:button("Greet", 20, 120, 120, 36, function(currentApp)
        currentApp:messageBox("Greeting", "Hello, " .. name:getText())
    end)
end)
```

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

Telnet interpreter instances intentionally register a restricted subset:
`Ping`, `StartServer`, `TelnetServer`, `GetCurrentDateTime`, `SetTinosVersion`,
`GetTinosVersion`, `ReadLine`, and filesystem globals. They do not register
application utilities, graphical APIs, `Shutdown`, `Reboot`, `Halt`, `Clear`,
`HTTPGet`, or `HTTPDownload`. This restriction is specific to remote Telnet
sessions; local system and desktop-launched Lua scripts get the full API.

## Coverage and unresolved issues

The registration chain was traced from
[`SystemInitializer`](Tinos3/SystemInitializer.cs) through
[`Tinos3Lua`](Tinos3.Abstractions/Lua/Tinos3/Tinos3Lua.cs),
[`RegisterFSApi`](Tinos3.Abstractions/Lua/Tinos3/Registers/RegisterFSApi.cs),
and [`RegisterHelper`](Tinos3.Abstractions/Lua/Tinos3/Helpers/RegisterHelper.cs)
to each delegate implementation. The desktop script runner receives this same
registration callback through [`GraphicsInitializer`](Tinos3.Graphical/GraphicsInitializer.cs)
and [`TDesktop`](Tinos3.Graphical/Desktop/TDesktop.cs). The built-in shell and
`LoadScript` evaluate scripts in the already-registered system interpreter;
Telnet creates interpreters with the restricted registration mode.

- **Verified custom globals in the normal interpreter:** 52.
- **Documented custom globals:** 52.
- **Undocumented registered globals:** 0.
- **Missing local registration paths:** none found in the inspected source;
  system and desktop-launched local scripts use the full registration path.
- **Restricted registration path:** Telnet sessions intentionally receive the
  documented reduced API set.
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
