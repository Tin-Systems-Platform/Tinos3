local windowId
local nameTextBoxId

function show_error(message)
    local dialogId, dialogError = MessageBox("Lua app error", message, "error")
    if not dialogId then
        print(dialogError)
    end
end

function greet_from_gui()
    local name, errorMessage = GetTextBoxText(windowId, nameTextBoxId)
    if not name then
        show_error(errorMessage)
        return
    end

    if name == "" then
        name = "Lua user"
    end
    MessageBox("Greeting", "Hello, " .. name .. "!", "information")
end

function file_selected(path)
    MessageBox("File selected", path, "information")
end

function open_file_dialog()
    local dialogId, errorMessage = OpenFileDialog("file_selected")
    if not dialogId then
        show_error(errorMessage)
    end
end

function gui_example()
    local errorMessage
    windowId, errorMessage = CreateWindow("Lua app", 80, 80, 360, 230)
    if not windowId then
        print(errorMessage)
        return
    end

    local added, widgetError = AddLabel(windowId, 20, 45, "Enter your name:")
    if not added then
        show_error(widgetError)
        return
    end

    nameTextBoxId, widgetError = AddTextBox(windowId, 20, 75, 250, 32, "")
    if not nameTextBoxId then
        show_error(widgetError)
        return
    end

    added, widgetError = AddButton(windowId, 20, 120, 140, 38, "Greet", "greet_from_gui")
    if not added then
        show_error(widgetError)
        return
    end

    added, widgetError = AddButton(windowId, 175, 120, 160, 38, "Open file...", "open_file_dialog")
    if not added then
        show_error(widgetError)
    end
end

local started, startError = startx("gui_example")
if not started then
    print(startError)
end
