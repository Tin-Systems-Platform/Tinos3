using Cosmos.Executable.Lua;
using Cosmos.Network.Telnet;
using System;
using System.Collections.Generic;
using System.Text;
using Tinos3.Abstractions.Lua.Tinos3;
using Tinos3.Scripts;


namespace Tinos3.Abstractions.Commands.Networking
{
    public class TelnetServe
    {
        public static void ServeTelnet(ushort port)
        {
            Console.WriteLine("[TELNET]: Starting Telnet server...");
            TelnetServer server = new(session =>
            {
                var lshScript = ScriptResources.Get("Tinos3.Scripts.shell.shellTelnet.lua");
                var lshScriptString = System.Text.Encoding.UTF8.GetString(lshScript);
                Cosmos.Executable.Lua.LuaInterpreter lua = new Cosmos.Executable.Lua.LuaInterpreter();
                Tinos3Lua.RegisterLuaFuncsToLuaInterpeter(lua, true);

                lua.DoString(lshScriptString);
            }, port)
            {
                // Optional: one line per connection, disconnection and failure.
                Log = message => Cosmos.Kernel.System.Diagnostics.Log.WriteString(message + "\n"),
            };

            server.Start();

            Console.WriteLine("[TELNET]: Telnet server started.");
        }
    

        public static int TelnetServerLua(ILuaState lua)
        {
            if (lua.GetTop() != 1 || !lua.IsNumber(1))
            {
                lua.PushString("Usage: TelnetServer(port)");
                lua.Error();
                return 0;
            }
            ushort port = (ushort)lua.ToInteger(1);
            ServeTelnet(port);
            return 0;
        }
    } 
}
