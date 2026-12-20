using System;
using System.IO;
using Tinos.Api.Networking.Core.Http;

namespace Tinos3.Abstractions.Networking.Http.Server.Utilities
{
    public class StaticFileHost : IStaticFileHost
    {
        public void ServeStaticFile(string filePath, HttpRequest request, ExtendedHttpResponse response)
        {
            // Check if the file exists
            if (!File.Exists(filePath))
            {
                response.StatusCode = 404;
                response.Body = "File not found";
                response.BodyBytes = null;
                return;
            }

            try
            {
                // Read the file content
                byte[] fileBytes = ReadFileBytes(filePath);

                // Determine the content type
                string contentType = GetContentType(filePath);

                // Set response headers
                SetResponseHeaders(response, contentType, fileBytes.Length);

                // Set the response body
                response.Body = null;
                response.BodyBytes = fileBytes;

                // Set status code
                response.StatusCode = 200;
            }
            catch (UnauthorizedAccessException)
            {
                response.StatusCode = 403;
                response.Body = "Access denied";
                response.BodyBytes = null;
            }
            catch (IOException)
            {
                response.StatusCode = 500;
                response.Body = "Internal server error";
                response.BodyBytes = null;
            }
        }

        private string GetContentType(string filePath)
        {
            string extension = Path.GetExtension(filePath).ToLowerInvariant();

            return extension switch
            {
                ".html" => "text/html",
                ".css" => "text/css",
                ".js" => "application/javascript",
                ".json" => "application/json",
                ".xml" => "application/xml",
                ".txt" => "text/plain",
                ".svg" => "image/svg+xml",
                ".png" => "image/png",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                ".ico" => "image/x-icon",
                ".wasm" => "application/wasm",
                _ => "application/octet-stream"
            };
        }

        private byte[] ReadFileBytes(string filePath)
        {
            return File.ReadAllBytes(filePath);
        }

        private void SetResponseHeaders(HttpResponse response, string contentType, long contentLength)
        {
            response.Headers["Content-Type"] = contentType;
            response.Headers["Content-Length"] = contentLength.ToString();
        }
    }
}