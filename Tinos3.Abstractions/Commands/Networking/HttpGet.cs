using Cosmos.Executable.Lua;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Authentication;
using System.Text;
using Tinos3.Abstractions.Networking.Http;
using ApiHttpRequest = Tinos.Api.Networking.Core.Http.HttpRequest;

namespace Tinos3.Abstractions.Commands.Networking
{
    public static class HttpGet
    {
        public static int Get(ILuaState lua)
        {
            var url = lua.ToString(1);
            if (string.IsNullOrWhiteSpace(url))
            {
                lua.PushNil();
                lua.PushString("Usage: HTTPGet <url>");
                return 2;
            }

            try
            {
                var client = new Tinos3.Abstractions.Networking.Http.HttpClient();
                client.SslProtocols = SslProtocols.None;
                var currentUrl = url;
                Tinos.Api.Networking.Core.Http.HttpResponse response;

                for (var redirects = 0; ; redirects++)
                {
                    response = client.SendRequest(new ApiHttpRequest
                    {
                        Method = "GET",
                        Url = currentUrl,
                        Headers = new Dictionary<string, string>()
                    });

                    if (response.StatusCode is not (301 or 302 or 303 or 307 or 308))
                    {
                        break;
                    }

                    if (redirects >= 5 ||
                        !response.Headers.TryGetValue("Location", out var location) ||
                        string.IsNullOrWhiteSpace(location) ||
                        !Uri.TryCreate(new Uri(currentUrl), location, out var redirectUri) ||
                        (redirectUri.Scheme != Uri.UriSchemeHttp && redirectUri.Scheme != Uri.UriSchemeHttps))
                    {
                        lua.PushNil();
                        lua.PushString("HTTP redirect failed or exceeded the 5 redirect limit.");
                        return 2;
                    }

                    currentUrl = redirectUri.ToString();
                }

                if (response.StatusCode < 200 || response.StatusCode >= 300)
                {
                    lua.PushNil();
                    lua.PushString($"HTTP request failed with status {response.StatusCode}.");
                    return 2;
                }

                lua.PushString(response.Body ?? string.Empty);
                return 1;
            }
            catch (Exception ex)
            {
                lua.PushNil();
                lua.PushString($"HTTP request failed: {GetExceptionDetails(ex)}");
                return 2;
            }
        }

        public static int Download(ILuaState lua)
        {
            var url = lua.ToString(1);
            var path = lua.ToString(2);
            var username = lua.ToString(3);
            var password = lua.ToString(4);

            if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(path))
            {
                lua.PushBoolean(false);
                lua.PushString("A URL and destination path are required.");
                return 2;
            }

            try
            {
                var fullPath = Tinos3.FS.Helpers.Command.File.ResolvePath(path);
                var client = new Tinos3.Abstractions.Networking.Http.HttpClient
                {
                    SslProtocols = SslProtocols.None
                };
                var originalUri = new Uri(url);
                var currentUrl = url;

                for (var redirects = 0; ; redirects++)
                {
                    using var request = new Cosmos.Network.Http.HttpRequestMessage(
                        new Cosmos.Network.Http.HttpMethod("GET"), currentUrl);

                    var requestUri = new Uri(currentUrl);
                    if (!string.IsNullOrEmpty(username) && HasSameOrigin(originalUri, requestUri))
                    {
                        var credentials = Convert.ToBase64String(
                            Encoding.UTF8.GetBytes($"{username}:{password ?? string.Empty}"));
                        request.Headers.Add("Authorization", $"Basic {credentials}");
                    }

                    using var response = client.Send(request);

                    var statusCode = (int)response.StatusCode;
                    if (statusCode is 301 or 302 or 303 or 307 or 308)
                    {
                        if (redirects >= 5 ||
                            !response.Headers.TryGetValues("Location", out var locations))
                        {
                            lua.PushBoolean(false);
                            lua.PushString("HTTP redirect failed or exceeded the 5 redirect limit.");
                            return 2;
                        }

                        var location = string.Join(", ", locations);
                        if (string.IsNullOrWhiteSpace(location) ||
                            !Uri.TryCreate(new Uri(currentUrl), location, out var redirectUri) ||
                            (redirectUri.Scheme != Uri.UriSchemeHttp && redirectUri.Scheme != Uri.UriSchemeHttps))
                        {
                            lua.PushBoolean(false);
                            lua.PushString("HTTP redirect returned an invalid Location URL.");
                            return 2;
                        }

                        currentUrl = redirectUri.ToString();
                        continue;
                    }

                    if (statusCode < 200 || statusCode >= 300)
                    {
                        lua.PushBoolean(false);
                        lua.PushString($"HTTP request failed with status {statusCode}.");
                        return 2;
                    }

                    var body = response.Content?.ReadAsByteArray() ?? Array.Empty<byte>();
                    System.IO.File.WriteAllBytes(fullPath, body);
                    break;
                }

                lua.PushBoolean(true);
                return 1;
            }
            catch (Exception ex)
            {
                lua.PushBoolean(false);
                lua.PushString($"Download failed: {GetExceptionDetails(ex)}");
                return 2;
            }
        }

        private static string GetExceptionDetails(Exception exception)
        {
            var details = exception.Message;
            for (var inner = exception.InnerException; inner is not null; inner = inner.InnerException)
            {
                details += $" -> {inner.Message}";
            }

            return details;
        }

        private static bool HasSameOrigin(Uri first, Uri second) =>
            string.Equals(first.Scheme, second.Scheme, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(first.Host, second.Host, StringComparison.OrdinalIgnoreCase) &&
            first.Port == second.Port;
    }
}
