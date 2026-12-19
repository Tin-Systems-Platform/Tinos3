using Cosmos.Executable.Lua;
using Cosmos.Kernel.System.Network;
using System;
using Tinos.Api.Networking.Core;

namespace Tinos3.Abstractions.Commands.Networking
{
    public class Ping
    {
        private const int PacketCount = 4;
        private const int TimeoutMilliseconds = 1000;

        public static void PingMain(string[] args)
        {
            if (args.Length < 1)
            {
                Console.WriteLine("Usage: ping <hostname>");
                return;
            }

            string hostname = args[0];
            try
            {
                Address? destination = Address.Parse(hostname);
                if (destination is null)
                {
                    var resolvedAddress = DnsResolver.Resolve(hostname, false, true);
                    destination = Address.Parse(resolvedAddress?.ToString() ?? string.Empty);
                }

                if (destination is null)
                {
                    Console.WriteLine($"Ping could not resolve {hostname}.");
                    return;
                }

                if (!destination.IsIpv4)
                {
                    Console.WriteLine("Ping currently supports IPv4 destinations only.");
                    return;
                }

                Console.WriteLine($"Pinging {hostname} [{destination}]:");

                int received = 0;
                int minimumTime = int.MaxValue;
                int maximumTime = 0;
                int totalTime = 0;

                using var pingClient = new IcmpClient();
                pingClient.Connect(destination);

                for (ushort sequence = 1; sequence <= PacketCount; sequence++)
                {
                    pingClient.SendEcho(1, sequence);
                    EndPoint source = new(destination, 0);
                    int elapsedMilliseconds = pingClient.Receive(ref source, TimeoutMilliseconds);

                    if (elapsedMilliseconds < 0)
                    {
                        Console.WriteLine("Request timed out.");
                        continue;
                    }

                    received++;
                    totalTime += elapsedMilliseconds;
                    minimumTime = Math.Min(minimumTime, elapsedMilliseconds);
                    maximumTime = Math.Max(maximumTime, elapsedMilliseconds);
                    Console.WriteLine($"Reply from {source.Address}: time={elapsedMilliseconds}ms");
                }

                int lost = PacketCount - received;
                Console.WriteLine($"Ping statistics for {destination}:");
                Console.WriteLine($"    Packets: Sent = {PacketCount}, Received = {received}, Lost = {lost} ({lost * 100 / PacketCount}% loss)");

                if (received > 0)
                {
                    Console.WriteLine($"Approximate round trip times: Minimum = {minimumTime}ms, Maximum = {maximumTime}ms, Average = {totalTime / received}ms");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error pinging {hostname}: {ex.Message}");
            }
        }

        public static int PingLua(ILuaState lua)
        {
            string hostname = lua.ToString(1);
            PingMain(hostname.Split(' '));
            return 0;
        }
    }
}
