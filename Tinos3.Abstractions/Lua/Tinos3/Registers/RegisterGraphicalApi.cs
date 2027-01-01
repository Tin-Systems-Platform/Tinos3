using Cosmos.Executable.Lua;
using Tinos3.Graphical.Lua;

namespace Tinos3.Abstractions.Lua.Tinos3.Registers
{
    class RegisterGraphicalApi
    {
        public static void RegisterGraphicalApiToLuaInterpeter(LuaInterpreter lua)
        {
            Console.WriteLine("[LUA]: Registering Graphical API functions to Lua interpreter...");
            GraphicalLuaApi.Register(lua);
            Console.WriteLine("[LUA]: Graphical API functions registered.");
        }
    }
}
