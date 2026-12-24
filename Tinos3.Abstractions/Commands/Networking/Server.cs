using Cosmos.Executable.Lua;
using System;
using System.Collections.Generic;
using Tinos.Api.Networking.Core.Http;
using Tinos3.Abstractions.Networking.Http.Server.Core;

namespace Tinos3.Abstractions.Commands.Networking
{
    public class Server
    {
        private static readonly Dictionary<int, HttpServer>
            RunningServers = new();

        public static void StartServer(
            string path,
            int port,
            Action<HttpRequest, HttpResponse>? requestHandler = null)
        {
            if (RunningServers.ContainsKey(port))
            {
                Console.WriteLine(
                    $"[HTTP]: Port {port} is already in use by Tinos3.");

                return;
            }

            var server = new HttpServer
            {
                Path = path,
                Port = port,
                RequestHandler = requestHandler
            };

            try
            {
                RunningServers.Add(port, server);

                server.Start();
            }
            catch (Exception exception)
            {
                RunningServers.Remove(port);

                Console.WriteLine(
                    $"[HTTP]: Failed to start server: {exception.Message}");
            }
        }

        public static void StopServer(int port)
        {
            if (!RunningServers.TryGetValue(
                port,
                out HttpServer server))
            {
                Console.WriteLine(
                    $"[HTTP]: No server found on port {port}.");

                return;
            }

            server.Stop();

            RunningServers.Remove(port);
        }

        public static int StartServerLua(ILuaState luaState)
        {
            string path = luaState.ToString(1);
            int port = (int)luaState.ToNumber(2);

            StartServer(path, port);

            return 0;
        }
    }
}