local TinosApp = {}
local App = {}
App.__index = App
local TextBox = {}
TextBox.__index = TextBox
local nextCallbackId = 0

local function requireResult(value, errorMessage)
	if value == nil then
		error(errorMessage or "Tinos app operation failed.", 3)
	end
	return value
end

local function removeCallback(app, callbackName)
	_G[callbackName] = nil
	for index = #app._callbacks, 1, -1 do
		if app._callbacks[index] == callbackName then
			table.remove(app._callbacks, index)
			return
		end
	end
end

local function bindCallback(app, callback)
	if type(callback) ~= "function" then
		error("Callback must be a function.", 3)
	end

	nextCallbackId = nextCallbackId + 1
	local callbackName = "__tinos_app_callback_" .. tostring(nextCallbackId)
	_G[callbackName] = function(...)
		callback(app, ...)
	end
	app._callbacks[#app._callbacks + 1] = callbackName
	return callbackName
end

local function ensureOpen(app)
	if app.closed then
		error("This Tinos app window is already closed.", 3)
	end
end

function App:_handleClosed()
	if self.closed then
		return
	end

	self.closed = true
	local onClose = self._onClose
	self._onClose = nil
	for index = #self._callbacks, 1, -1 do
		_G[self._callbacks[index]] = nil
	end
	self._callbacks = {}

	if onClose then
		onClose(self)
	end
end

function TinosApp.new(options)
	if type(options) ~= "table" then
		error("TinosApp.new expects an options table.", 2)
	end

	local title = options.title or "Tinos app"
	local x = options.x
	local y = options.y
	local width = options.width
	local height = options.height
	if x == nil then x = 40 end
	if y == nil then y = 40 end
	if width == nil then width = 420 end
	if height == nil then height = 300 end

	local windowId, errorMessage = CreateWindow(title, x, y, width, height)
	requireResult(windowId, errorMessage)

	local app = setmetatable({
		windowId = windowId,
		closed = false,
		_callbacks = {},
		_onClose = nil
	}, App)
	local closeCallback = bindCallback(app, function(currentApp)
		currentApp:_handleClosed()
	end)
	local registered, registerError = SetWindowCloseCallback(windowId, closeCallback)
	if not registered then
		removeCallback(app, closeCallback)
		CloseWindow(windowId)
		error(registerError, 2)
	end
	return app
end

function TinosApp.run(options, build)
	if type(build) ~= "function" then
		error("TinosApp.run expects a build function.", 2)
	end

	local app = TinosApp.new(options)
	local succeeded, buildError = pcall(build, app)
	if not succeeded then
		app:close()
		error(buildError, 2)
	end
	return app
end

function App:label(text, x, y)
	ensureOpen(self)
	requireResult(AddLabel(self.windowId, x, y, text))
	return self
end

function App:textbox(x, y, width, height, initialText)
	ensureOpen(self)
	local textBoxId, errorMessage = AddTextBox(self.windowId, x, y, width, height, initialText or "")
	requireResult(textBoxId, errorMessage)
	return setmetatable({ app = self, id = textBoxId }, TextBox)
end

function TextBox:getText()
	ensureOpen(self.app)
	local text, errorMessage = GetTextBoxText(self.app.windowId, self.id)
	return requireResult(text, errorMessage)
end

function TextBox:setText(text)
	ensureOpen(self.app)
	requireResult(SetTextBoxText(self.app.windowId, self.id, text))
	return self
end

function App:button(text, x, y, width, height, callback)
	ensureOpen(self)
	local callbackName = bindCallback(self, callback)
	local added, errorMessage = AddButton(self.windowId, x, y, width, height, text, callbackName)
	if not added then
		removeCallback(self, callbackName)
		error(errorMessage, 2)
	end
	return self
end

function App:setTitle(title)
	ensureOpen(self)
	requireResult(SetWindowTitle(self.windowId, title))
	return self
end

function App:onClose(callback)
	ensureOpen(self)
	if type(callback) ~= "function" then
		error("Close callback must be a function.", 2)
	end
	self._onClose = callback
	return self
end

function App:messageBox(title, message, kind)
	ensureOpen(self)
	local windowId, errorMessage = MessageBox(title, message, kind)
	return requireResult(windowId, errorMessage)
end

function App:openFileDialog(callback)
	ensureOpen(self)
	local callbackName = bindCallback(self, callback)
	local windowId, errorMessage = OpenFileDialog(callbackName)
	if not windowId then
		removeCallback(self, callbackName)
		error(errorMessage, 2)
	end
	return windowId
end

function App:close()
	ensureOpen(self)
	requireResult(CloseWindow(self.windowId))
end

_G.TinosApp = TinosApp
