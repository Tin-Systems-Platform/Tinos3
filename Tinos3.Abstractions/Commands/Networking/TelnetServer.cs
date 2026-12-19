using System;
using System.Collections.Generic;
using System.Text;
using Cosmos.Executable.Lua;
using Cosmos.Network.Telnet;


namespace Tinos3.Abstractions.Commands.Networking
{
    public class TelnetServe
    {
        public static void ServeTelnet(ushort port)
        {
            Console.WriteLine("[TELNET]: Starting Telnet server...");
            TelnetServer server = new(session =>
            {
                Console.WriteLine("Welcome, " + session.Name);

                while (Console.ReadLine() is { } line && line != "exit")
                {
                    Console.WriteLine("You typed: " + line);
                }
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
