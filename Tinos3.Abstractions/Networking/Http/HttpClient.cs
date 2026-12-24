using Tinos.Api.Networking.Interfaces;
using System;
using System.Globalization;
using System.Text;
using ApiHttpRequest = Tinos.Api.Networking.Core.Http.HttpRequest;
using ApiHttpResponse = Tinos.Api.Networking.Core.Http.HttpResponse;

namespace Tinos3.Abstractions.Networking.Http
{
    public class HttpClient : Cosmos.Network.Http.HttpClient, IHttpClient
    {
        private static readonly string[] ResponseHeaderNames =
     [
         "Accept-Ranges", "Age", "Cache-Control", "Connection", "Date", "ETag",
        "Expires", "Keep-Alive", "Location", "Pragma", "Proxy-Authenticate",
        "Retry-After", "Server", "Trailer", "Transfer-Encoding", "Upgrade",
        "Vary", "Via", "Warning", "WWW-Authenticate"
     ];

        private static readonly string[] ContentHeaderNames =
        [
            "Content-Disposition", "Content-Encoding", "Content-Language", "Content-Length",
        "Content-Location", "Content-MD5", "Content-Range", "Content-Type",
        "Expires", "Last-Modified"
        ];

        public ApiHttpResponse SendRequest(ApiHttpRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentException.ThrowIfNullOrWhiteSpace(request.Method);
            ArgumentException.ThrowIfNullOrWhiteSpace(request.Url);
            ArgumentNullException.ThrowIfNull(request.Headers);
            if (!IsValidToken(request.Method))
            {
                throw new ArgumentException("The HTTP method must be a valid token.", nameof(request));
            }

            ValidateRequestUrl(request.Url);

            if (!string.IsNullOrWhiteSpace(request.Protocol) &&
                !string.Equals(request.Protocol, "1.1", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(request.Protocol, "HTTP/1.1", StringComparison.OrdinalIgnoreCase))
            {
                throw new NotSupportedException("Cosmos.Network.Http supports HTTP/1.1 only.");
            }

            using var cosmosRequest = new Cosmos.Network.Http.HttpRequestMessage(
                new Cosmos.Network.Http.HttpMethod(request.Method),
                request.Url);

            if (request.Body is not null)
            {
                cosmosRequest.Content = new Cosmos.Network.Http.StringContent(request.Body, Encoding.UTF8);
            }

            foreach (var header in request.Headers)
            {
                if (!IsValidToken(header.Key))
                {
                    throw new ArgumentException($"'{header.Key}' is not a valid HTTP header name.", nameof(request));
                }

                if (string.IsNullOrEmpty(header.Value) || !IsValidHeaderValue(header.Value))
                {
                    throw new ArgumentException($"The value for header '{header.Key}' is invalid.", nameof(request));
                }

                if (IsContentHeader(header.Key))
                {
                    cosmosRequest.Content ??= new Cosmos.Network.Http.StringContent(string.Empty, Encoding.UTF8);

                    if (string.Equals(header.Key, "Content-Type", StringComparison.OrdinalIgnoreCase))
                    {
                        cosmosRequest.Content.Headers.Remove(header.Key);
                        cosmosRequest.Content.Headers.Add(header.Key, header.Value);
                    }
                    else if (string.Equals(header.Key, "Content-Length", StringComparison.OrdinalIgnoreCase))
                    {
                        if (!long.TryParse(header.Value, NumberStyles.None, CultureInfo.InvariantCulture, out var contentLength) ||
                            contentLength != cosmosRequest.Content.Headers.ContentLength)
                        {
                            throw new ArgumentException(
                                "Content-Length must match the UTF-8 encoded request body length.",
                                nameof(request));
                        }
                    }
                    else
                    {
                        cosmosRequest.Content.Headers.Add(header.Key, header.Value);
                    }
                }
                else
                {
                    cosmosRequest.Headers.Add(header.Key, header.Value);
                }
            }

            using var cosmosResponse = Send(cosmosRequest);
            var content = cosmosResponse.Content;
            var response = new ApiHttpResponse
            {
                StatusCode = (int)cosmosResponse.StatusCode,
                Body = content?.ReadAsString() ?? string.Empty,
                Headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            };

            CopyHeaders(cosmosResponse.Headers, response.Headers, ResponseHeaderNames);
            if (content is not null)
            {
                CopyHeaders(content.Headers, response.Headers, ContentHeaderNames);
            }

            return response;
        }

        private void ValidateRequestUrl(string requestUrl)
        {
            if (!Uri.TryCreate(requestUrl, UriKind.RelativeOrAbsolute, out var requestUri))
            {
                throw new ArgumentException("The request URL is malformed.", nameof(requestUrl));
            }

            var destination = requestUri.IsAbsoluteUri
                ? requestUri
                : BaseAddress ?? throw new ArgumentException(
                    "A relative request URL requires a BaseAddress.",
                    nameof(requestUrl));

            if (destination.Scheme != Uri.UriSchemeHttp && destination.Scheme != Uri.UriSchemeHttps)
            {
                throw new NotSupportedException("Only HTTP and HTTPS request URLs are supported.");
            }
        }

        private static bool IsContentHeader(string headerName) =>
            headerName.StartsWith("Content-", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(headerName, "Expires", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(headerName, "Last-Modified", StringComparison.OrdinalIgnoreCase);

        private static bool IsValidToken(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            foreach (var character in value)
            {
                if (!((character >= '0' && character <= '9') ||
                      (character >= 'A' && character <= 'Z') ||
                      (character >= 'a' && character <= 'z') ||
                      "!#$%&'*+-.^_`|~".Contains(character)))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsValidHeaderValue(string value)
        {
            foreach (var character in value)
            {
                if ((character < ' ' && character != '\t') || character == '\u007f')
                {
                    return false;
                }
            }

            return true;
        }

        private static void CopyHeaders(
            Cosmos.Network.Http.Headers.HttpHeaders source,
            Dictionary<string, string> destination,
            IEnumerable<string> names)
        {
            // Cosmos.Network.Http 3.0.0 supports lookups but does not expose header enumeration.
            foreach (var name in names)
            {
                if (source.TryGetValues(name, out var values))
                {
                    destination[name] = string.Join(", ", values);
                }
            }
        }
    }
}
