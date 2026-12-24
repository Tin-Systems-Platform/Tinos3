using Cosmos.Executable.Lua;
using System;
using System.Collections.Generic;
using System.IO;
using Tinos3.Abstractions.Networking.Http;
using Tinos3.FS.Helpers.Command;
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
                lua.PushString($"HTTP request failed: {ex.Message}");
                return 2;
            }
        }

        public static int Save(ILuaState lua)
        {
            var path = lua.ToString(1);
            var body = lua.ToString(2);

            if (string.IsNullOrWhiteSpace(path) || body is null)
            {
                lua.PushBoolean(false);
                lua.PushString("A destination path and response body are required.");
                return 2;
            }

            try
            {
                var fullPath = Tinos3.FS.Helpers.Command.File.ResolvePath(path);
                System.IO.File.WriteAllText(fullPath, body);
                lua.PushBoolean(true);
                return 1;
            }
            catch (Exception ex)
            {
                lua.PushBoolean(false);
                lua.PushString($"Unable to save download: {ex.Message}");
                return 2;
            }
        }
    }
}
