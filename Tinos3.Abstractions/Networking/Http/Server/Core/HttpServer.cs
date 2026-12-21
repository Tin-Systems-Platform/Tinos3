using Cosmos.Network.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Tinos.Api.Networking.Core.Http;
using Tinos.Api.Networking.Http.Server;
using Tinos.Api.Networking.Interfaces;
using Tinos3.Abstractions.Networking.Http.Server.Utilities;

namespace Tinos3.Abstractions.Networking.Http.Server.Core
{
    public class HttpServer : IHttpServer
    {
        public string Path { get; set; } = string.Empty;

        public int Port { get; set; }

        public Action<HttpRequest, HttpResponse>? RequestHandler { get; set; }

        private HttpListener? _listener;

        private readonly StaticFileHost _staticFileHost = new();

        private readonly HttpServer _httpServer = new();

        public bool IsRunning { get; private set; }

        public void Start()
        {
            if (IsRunning)
                throw new InvalidOperationException(
                    "HTTP server is already running.");

            if (Port < 1 || Port > 65535)
                throw new ArgumentOutOfRangeException(nameof(Port));

            Console.WriteLine(
                $"[HTTP]: Starting server on port {Port}...");

            if (!string.IsNullOrEmpty(Path))
            {
                if (!Directory.Exists(Path))
                    throw new DirectoryNotFoundException(
                        $"Static directory not found: {Path}");

                Console.WriteLine(
                    $"[HTTP]: Serving static files from {Path}");
            }

            var listener = new HttpListener("http");

            _listener = listener;
            _listener.Start();

            IsRunning = true;

            while (_listener.IsListening)
            {
                HttpListenerContext context;

                try
                {
                    context = _listener.GetContext();
                }
                catch (Exception exception)
                {
                    if (!IsRunning)
                        break;

                    Console.WriteLine(
                        $"[HTTP]: Listener error: {exception.Message}");

                    continue;
                }

                if (context == null)
                    break;

                HandleRequest(context);
            }
        }

        public void Stop()
        {
            if (!IsRunning)
                return;

            Console.WriteLine("[HTTP]: Stopping HTTP server...");

            IsRunning = false;

            _httpServer.Stop();
            _listener.Stop();
            _listener.Close();
        }

        private void HandleRequest(HttpListenerContext context)
        {
            HttpRequest request = ConvertRequest(context.Request);

            ExtendedHttpResponse response = new ExtendedHttpResponse();

            try
            {
                // Dynamic request handling takes priority.
                if (RequestHandler != null)
                {
                    RequestHandler.Invoke(request, response);
                }
                // Otherwise, attempt static file serving.
                else if (!string.IsNullOrEmpty(Path))
                {
                    string requestedPath = request.Url ?? "/";

                    if (requestedPath == "/")
                        requestedPath = "/index.html";

                    string filePath = System.IO.Path.Combine(
                        Path,
                        requestedPath.TrimStart('/').Replace(
                            '/',
                            System.IO.Path.DirectorySeparatorChar));

                    _staticFileHost.ServeStaticFile(
                        filePath,
                        request,
                        response);
                }
                else
                {
                    response.StatusCode = 404;
                    response.Body = "No request handler configured.";
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(
                    $"[HTTP]: Request error: {exception.Message}");

                response.StatusCode = 500;
                response.Body = "Internal server error.";
                response.BodyBytes = null;
            }

            WriteResponse(context.Response, response);
        }

        private HttpRequest ConvertRequest(HttpListenerRequest source)
        {
            var request = new HttpRequest
            {
                Method = source.HttpMethod,
                Url = source.RawUrl,
                Protocol = source.ProtocolVersion.ToString(),
                Headers = new Dictionary<string, string>(
                    StringComparer.OrdinalIgnoreCase)
            };

            foreach (string key in source.Headers.AllKeys)
            {
                if (key != null)
                    request.Headers[key] = source.Headers[key];
            }

            request.Body = source.InputStream != null
                ? new StreamReader(source.InputStream).ReadToEnd()
                : string.Empty;

            return request;
        }

        private void WriteResponse(
            HttpListenerResponse source,
            ExtendedHttpResponse response)
        {
            source.StatusCode = response.StatusCode;

            foreach (var header in response.Headers)
            {
                source.Headers.Add(header.Key, header.Value);
            }

            byte[] buffer = response.BodyBytes ??
                Encoding.UTF8.GetBytes(response.Body ?? "");

            source.ContentLength64 = buffer.Length;

            using (var output = source.OutputStream)
            {
                output.Write(buffer, 0, buffer.Length);
            }
        }
    }
}