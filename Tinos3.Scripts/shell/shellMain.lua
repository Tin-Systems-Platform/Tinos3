
if not LSH_GUI_MODE then
    print("LSH: Initialized.")
end

local function ParseCommand(input)
    local command, arguments =
        input:match("^%s*(%S+)%s*(.-)%s*$")

    return command, arguments
end

local function ParseWgetArguments(arguments)
    local tokens = {}
    for token in arguments:gmatch("%S+") do
        tokens[#tokens + 1] = token
    end

    local username, password
    local positional = {}
    local index = 1

    while index <= #tokens do
        local token = tokens[index]
        local userValue = token:match("^%-%-user=(.*)$")
        local passwordValue = token:match("^%-%-password=(.*)$")

        if token == "--user" or token == "-u" then
            username = tokens[index + 1]
            index = index + 2
        elseif userValue ~= nil then
            username = userValue
            index = index + 1
        elseif token == "--password" then
            password = tokens[index + 1]
            index = index + 2
        elseif passwordValue ~= nil then
            password = passwordValue
            index = index + 1
        else
            positional[#positional + 1] = token
            index = index + 1
        end
    end

    if username and password == nil then
        local user, embeddedPassword = username:match("^([^:]*):(.*)$")
        if user then
            username = user
            password = embeddedPassword
        end
    end

    return positional[1], positional[2], username, password
end

local function ExecuteLua(source, chunkName)
    local chunk, compileError = load(source, chunkName)

    if not chunk then
        print("Lua syntax error: " .. tostring(compileError))
        return
    end

    local ok, result = pcall(chunk)

    if not ok then
        print("Lua runtime error: " .. tostring(result))
    elseif result ~= nil then
        print(result)
    end
end

while true do
    if not LSH_GUI_MODE then
        io.write("LSH> ")
    end

    local input = ReadLine()

    if input == nil then
        break
    end

    local command, arguments = ParseCommand(input)

    if not command or command == "" then
        -- Ignore empty input.

    elseif command == "poweroff" then
        Shutdown()
        break

    elseif command == "reboot" then
        Reboot()
        break

    elseif command == "help" then
        print("Available commands:")
        print("  poweroff, reboot, halt  - Power controls")
        print("  help, ver, clear        - Shell info")
        print("  ls [path], dir [path]  - List files")
        print("  cat <file>             - Show a file")
        print("  cp <src> <dest>        - Copy a file")
        print("  mv <src> <dest>        - Move a file")
        print("  mvdir <src> <dest>     - Move a directory")
        print("  rm <path>              - Remove a file")
        print("  mkdir <path>           - Create a directory")
        print("  rmdir <path>           - Remove a directory")
        print("  ren <path> <name>      - Rename a file")
        print("  rend <path> <name>     - Rename a directory")
        print("  touch <file>           - Create an empty file")
        print("  nano <file>            - Edit a file")
        print("  run <script.lua>       - Run a Lua script")
        print("  ping <host>            - Ping a host")
        print("  curl <url>             - Print a web response")
        print("  wget [options] <url> [file] - Download to /mnt")
        print("    --user U --password P - HTTP Basic auth")
        print("  fdisk                  - Manage disks")
        print("  disksetup              - Guided disk partitioning and formatting")
        print("  serve <path> <port>    - Start web server")
        print("  Other input            - Run Lua code")

    elseif command == "ver" then
        print("Tinos Version: " .. tostring(GetTinosVersion()))
        print("Lua Version: " .. _VERSION)
        print("Tinos, an OS powered by Lua, C# and determination")

    elseif command == "fdisk" then
        if LSH_GUI_MODE then
            print("fdisk requires interactive console input and is unavailable in the GUI terminal.")
        else
            FDiskMain()
        end

    elseif command == "disksetup" then
        if LSH_GUI_MODE then
            print("disksetup requires interactive console input and is unavailable in the GUI terminal.")
        else
            DiskSetupMain()
        end

    elseif command == "ls" or command == "dir" then
        local path = arguments ~= "" and arguments or "/mnt"
        ListFiles(path, command == "ls")

    elseif command == "ping" then
        if arguments == "" then
            print("Usage: ping <hostname>")
        else
            Ping(arguments)
        end


    elseif command == "curl" then
        if arguments == "" then
            print("Usage: curl <url>")
        else
            local body, err = HTTPGet(arguments)
            if body == nil then
                print(tostring(err))
            else
                print(body)
            end
        end

    elseif command == "wget" then
        local url, destination, username, password = ParseWgetArguments(arguments)
        if not url or url == "" then
            print("Usage: wget [--user user] [--password pass] <url> [file]")
        else
            if not destination then
                destination = url:match("/([^/?#]+)[?#]?[^/]*$") or "download"
            end
            local saved, err = HTTPDownload(url, destination, username, password)
            if not saved then
                print(tostring(err))
            else
                print("Saved to " .. destination)
            end
        end

    elseif command == "telnet" then
        port = tonumber(arguments) or 23
        TelnetServer(port)

    elseif command == "cat" then
        if arguments == "" then
            print("Usage: cat <file>")
        else
            ReadFile(arguments)
        end

    elseif command == "cp" then
        local source, destination =
            arguments:match("^(%S+)%s+(%S+)$")

        if source and destination then
            CopyFile(source, destination)
        else
            print("Usage: cp <source> <destination>")
        end

    elseif command == "run" then
        if arguments == "" then
            print("Usage: run <script.lua>")
        else
            local ok, source = pcall(LoadScript, arguments)

            if not ok then
                print("Unable to load script: " .. tostring(source))
            elseif type(source) ~= "string" then
                print("Unable to load script: invalid file contents")
            else
                ExecuteLua(source, "@" .. arguments)
            end
        end

    elseif command == "clear" then
        Clear()

        elseif command == "mkdir" then
        if arguments == "" then
            print("Usage: mkdir <path>")
        else
            MakeDirectory(arguments)
        end

    elseif command == "rmdir" then
        if arguments == "" then
            print("Usage: rmdir <path>")
        else
            RemoveDirectory(arguments)
        end

    elseif command == "rm" then
        if arguments == "" then
            print("Usage: rm <path>")
        else
            RemoveFile(arguments)
        end

    elseif command == "mv" then
        local source, destination =
            arguments:match("^(%S+)%s+(%S+)$")

        if source and destination then
            MoveFile(source, destination)
        else
            print("Usage: mv <source> <destination>")
        end

    elseif command == "mvdir" then
        local source, destination =
            arguments:match("^(%S+)%s+(%S+)$")

        if source and destination then
            MoveDirectory(source, destination)
        else
            print("Usage: mvdir <source> <destination>")
        end

    elseif command == "ren" then
        local path, newName =
            arguments:match("^(%S+)%s+(%S+)$")

        if path and newName then
            RenameFile(path, newName)
        else
            print("Usage: ren <path> <newname>")
        end

    elseif command == "touch" then
        if arguments == "" then
            print("Usage: touch <file>")
        else
            MakeFile(arguments)
        end

    elseif command == "nano" then
        if LSH_GUI_MODE then
            print("nano requires direct keyboard input. Open the file in Notepad instead.")
        else
            NanoMain(arguments)
        end

    elseif command == "halt" then
        Halt()
        break

    elseif command == "serve" then
        local path, port = arguments:match("^(%S+)%s+(%d+)$")

        if path and port then
            StartServer(path, tonumber(port))
        else
            print("Usage: serve <path> <port>")
    end

    elseif command == "rend" then
        local path, newName =
            arguments:match("^(%S+)%s+(%S+)$")

        if path and newName then
            RenameDirectory(path, newName)
        else
            print("Usage: rend <path> <newname>")
        end
    else
        ExecuteLua(input, "=LSH")
    end
end
