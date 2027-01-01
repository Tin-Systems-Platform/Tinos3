using Cosmos.Executable.Lua;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using Tinos3.Abstractions.Lua.Tinos3;
using Tinos3.Abstractions.Networking;
using Tinos3.Api.Internal;
using Tinos3.Api.SysConfig;
using Tinos3.Api.Utilities;
using Tinos3.Audio;
using Tinos3.FS;
using Tinos3.Graphical;
using Tinos3.Graphical.Desktop;
using Tinos3.Scripts;

namespace Tinos3
{
    public class SystemInitializer
    {
        public LuaInterpreter lua;
        public Shell.Shell shell = new Shell.Shell();

        private static GlobalVars globalVars = new GlobalVars();
        private bool _modeLoaded;
        private bool _graphicalMode;
        private bool _shellStarted;

        public void SysInit()
        {
            Console.WriteLine("[KERNEL]: Initializing system...");
            globalVars.isDesktopRunning = false;
            RegisterFSActions.InitFS();
            lua = new LuaInterpreter();

            Tinos3Lua.RegisterLuaFuncsToLuaInterpeter(lua, false);

            Console.WriteLine("[LUA]: Testing registered function...");
            lua.DoString("assert(type(GetTinosVersion) == 'function')");
            Console.WriteLine("[LUA]: Function exists!");
            Console.WriteLine("[LUA]: Testing function execution...");
            lua.DoString("assert(load('print(\"Hello, World!\")') ~= nil)");
            Console.WriteLine("[LUA]: Function executed successfully!");

            Console.WriteLine("[KERNEL]: System panic handler initialization started...");
            PanicHandler.Initialize();
            Console.WriteLine("[KERNEL]: System panic handler initialized successfully!");

            TVersion.SetTinosVersion("Tinos3 0.3.0 beta 1");


            Tinos3Network.Initialize();
            AudioSystemInitializer.CheckAudioDevices();
            AudioSystemInitializer.TestAudio();
            Native.test();

            Span<byte> buffer = stackalloc byte[64];

            int length = Native.GetStatusText(buffer);

            string text = System.Text.Encoding.ASCII.GetString(buffer[..length]);
            Console.WriteLine(text);

            try
            {
                Directory.CreateDirectory("mnt/config");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[KERNEL]: Error creating config directory: {ex.Message}");
            }


            GraphicsInitializer.Initialize(ExecuteLshCommand,
                interpreter => Tinos3Lua.RegisterLuaFuncsToLuaInterpeter(interpreter, false));

            Console.WriteLine("[KERNEL]: System initialized.");
        }

        private string ExecuteLshCommand(string command)
        {
            TextReader? previousInput = lua.Input;
            TextWriter? previousOutput = lua.Output;
            TextWriter? previousError = lua.Error;
            TextReader previousConsoleInput = Console.In;
            TextWriter previousConsoleOutput = Console.Out;
            TextWriter previousConsoleError = Console.Error;
            using var input = new StringReader(command + "\n");
            using var output = new StringWriter();

            try
            {
                lua.Input = input;
                lua.Output = output;
                lua.Error = output;
                Console.SetIn(input);
                Console.SetOut(output);
                Console.SetError(output);
                lua.DoString("LSH_GUI_MODE = true; ReadLine = function() return io.read() end; Clear = function() end");
                lua.DoString(Encoding.UTF8.GetString(ScriptResources.Get("Tinos3.Scripts.shell.shellMain.lua")));
                return output.ToString();
            }
            finally
            {
                lua.Input = previousInput;
                lua.Output = previousOutput;
                lua.Error = previousError;
                Console.SetIn(previousConsoleInput);
                Console.SetOut(previousConsoleOutput);
                Console.SetError(previousConsoleError);
            }
        }

        public void SysRun()
        {
            if (!_modeLoaded)
            {
                var graphicalConfig = new GraphicalConfig();
                graphicalConfig.GetConfig();
                _graphicalMode = graphicalConfig.EnableGraphicalMode;
                globalVars.isDesktopRunning = _graphicalMode;
                _modeLoaded = true;
            }

            if (_graphicalMode)
            {
                GraphicsInitializer.Draw();
                Thread.Sleep(15);
                return;
            }

            if (!_shellStarted)
            {
                Console.WriteLine("[KERNEL]: Graphical mode disabled. Starting shell...");
                _shellStarted = true;
                shell.ShellMain(lua);
            }
        }
    }
}
