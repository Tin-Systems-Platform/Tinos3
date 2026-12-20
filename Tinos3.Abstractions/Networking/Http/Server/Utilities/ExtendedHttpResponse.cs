using System;
using System.Collections.Generic;
using System.Text;
using Tinos.Api.Networking.Core.Http;

namespace Tinos3.Abstractions.Networking.Http.Server.Utilities
{
    public class ExtendedHttpResponse : HttpResponse
    {
        public byte[]? BodyBytes { get; set; }
    }
}
