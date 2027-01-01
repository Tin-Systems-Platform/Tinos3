local app = TinosApp.run({
    title = "Lua App Framework Example",
    x = 80,
    y = 80,
    width = 460,
    height = 330
}, function(app)
    app:label("Enter your name:", 20, 48)
    local name = app:textbox(20, 76, 400, 32, "")

    app:button("Greet", 20, 120, 120, 38, function(currentApp)
        local value = name:getText()
        if value == "" then
            value = "Lua user"
        end
        currentApp:messageBox("Greeting", "Hello, " .. value .. "!", "information")
    end)

    app:label("Selected file:", 20, 174)
    local selectedFile = app:textbox(20, 202, 400, 32, "")

    app:button("Choose file...", 20, 250, 150, 38, function(currentApp)
        currentApp:openFileDialog(function(_, path)
            selectedFile:setText(path)
            currentApp:setTitle("File: " .. path)
        end)
    end)
    app:button("Close", 188, 250, 100, 38, function(currentApp)
        currentApp:close()
    end)
    app:onClose(function()
        print("Lua app window closed.")
    end)
end)
