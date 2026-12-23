using System;
using System.Collections.Generic;
using Tinos.Api.Networking.Core.Http;

namespace Tinos3.Abstractions.Networking.Http.Server.Utilities
{
    public class ExtendedHttpResponse : HttpResponse
    {
        public ExtendedHttpResponse()
        {
            Headers = new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase);
        }

        public byte[]? BodyBytes { get; set; }
    }
}
