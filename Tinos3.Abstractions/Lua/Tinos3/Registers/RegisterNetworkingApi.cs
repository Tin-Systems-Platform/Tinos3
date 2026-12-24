using Cosmos.Executable.Lua;
using System;
using System.Collections.Generic;
using System.Text;
using Tinos.Api.Common.Lua;
using Tinos3.Abstractions.Commands.Networking;


namespace Tinos3.Abstractions.Lua.Tinos3.Registers
{
    public class RegisterNetworkingApi : ILuaApiRegister
    {
        private readonly ILuaState lua;

        public RegisterNetworkingApi(ILuaState lua)
        {
            this.lua = lua ?? throw new ArgumentNullException(nameof(lua));
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public void Register()
        {
            RegisterLuaFunc.Register(lua, Ping.PingLua, "Ping");
            RegisterLuaFunc.Register(lua, Server.StartServerLua, "StartServer");
            RegisterLuaFunc.Register(lua, TelnetServe.TelnetServerLua, "TelnetServer");
        }
    }
}
