using System;
using System.Collections.Generic;
using System.Text;
using Tinos.Api.Networking.Core.Http;

namespace Tinos3.Abstractions.Networking.Http.Server.Utilities
{
    /// <summary>
    /// Defines the interface for a static file host that serves static files over HTTP.
    /// Might become part of the Tinos.Api.Networking nuget package in the future, but for now it is part of Tinos3.Abstractions.Networking.Http.Server.Utilities.
    /// </summary>
    public interface IStaticFileHost
    {
        /// <summary>
        /// Serves a static file over HTTP.
        /// </summary>
        /// <param name="filePath">The path to the static file to serve.</param>
        /// <param name="request">The HTTP request object.</param>
        /// <param name="response">The HTTP response object.</param>
        void ServeStaticFile(string filePath, HttpRequest request, ExtendedHttpResponse response);
    }
}
