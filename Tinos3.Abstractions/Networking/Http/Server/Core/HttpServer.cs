using Cosmos.Network.Http;
using System;
using System.Collections.Generic;
using System.Text;
using Tinos.Api.Networking.Core.Http;
using Tinos.Api.Networking.Http.Server;
using Tinos.Api.Networking.Interfaces;
using Tinos3.Abstractions.Networking.Http.Server.Utilities;
using TinOSHttpServer = Tinos.Api.Networking.Http.Server;

namespace Tinos3.Abstractions.Networking.Http.Server.Core
{
    public class HttpServer : IHttpServer
    {

        public string Path { get; set; }

        public int Port { get; set; }
        public Action<HttpRequest, HttpResponse>? RequestHandler { get; set; }

        private static int _port;

        private TinOSHttpServer.HttpServer _httpServer = new TinOSHttpServer.HttpServer(_port);

        ExtendedHttpResponse _extendedResponse = new ExtendedHttpResponse();
        HttpRequest _request = new HttpRequest();

        public Action<HttpRequest, ExtendedHttpResponse>? ExtendedRequestHandler { get; set; }

        private HttpListener _listener;
        public void Start()
        {
            if (RequestHandler == null)
            {
                throw new InvalidOperationException("RequestHandler must be set before starting the server.");
            }

            if (string.IsNullOrEmpty(Path))
            {
                Console.WriteLine("[HTTP]: Path is not set, not serving static files.");

                _httpServer.RequestHandler = (request, response) =>
                {
                    RequestHandler.Invoke(request, response);
                };

                var listener = new HttpListener("http")
                {
                };

                _listener = listener;
                _listener.Start();

                while (_listener.IsListening)
                {
                    HttpListenerContext context = _listener.GetContext();

                    if (context == null)
                        break;

                    HandleRequest(context);
                }
            }
            else
            {
                Console.WriteLine($"[HTTP]: Serving static files from path: {Path}");
                
                StaticFileHost _staticFileHost = new StaticFileHost();

                _staticFileHost.ServeStaticFile(Path, _request, _extendedResponse);
            }
        }

        public void Stop()
        { 
            Console.WriteLine("[HTTP]: Stopping HTTP server...");

            // Stop the underlying HTTP server
            _httpServer.Stop();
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


            request.Body = source.InputStream != null ? new StreamReader(source.InputStream).ReadToEnd() : string.Empty;

            return request;
        }

        private void WriteResponse(HttpListenerResponse source, HttpResponse response)
        {
            source.StatusCode = response.StatusCode;

            foreach (var header in response.Headers)
            {
                source.Headers.Add(header.Key, header.Value);
            }

            if (!string.IsNullOrEmpty(response.Body))
            {
                byte[] buffer = System.Text.Encoding.UTF8.GetBytes(response.Body);
                source.ContentLength64 = buffer.Length;
                using (var output = source.OutputStream)
                {
                    output.Write(buffer, 0, buffer.Length);
                }
            }
        }

        private void HandleRequest(HttpListenerContext context)
        {
            HttpRequest request = ConvertRequest(context.Request);
            HttpResponse response = new HttpResponse();

            if (RequestHandler == null)
            {
                response.StatusCode = 503;
                response.Body = "No request handler registered.";
            }
            else
            {
                RequestHandler.Invoke(request, response);
            }

            WriteResponse(context.Response, response);
        }
    }
}
