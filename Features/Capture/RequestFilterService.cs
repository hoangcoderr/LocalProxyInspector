using System;
using LocalProxyInspector.Models;

namespace LocalProxyInspector.Features.Capture
{
    public static class RequestFilterService
    {
        public static bool Matches(RequestInfo request, string search, string method)
        {
            bool methodMatch = method == "All" ||
                               string.Equals(request.Method, method, StringComparison.OrdinalIgnoreCase);

            if (!methodMatch)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(search))
            {
                return true;
            }

            string normalized = search.ToLowerInvariant();

            return (request.Host?.ToLowerInvariant().Contains(normalized) ?? false) ||
                   (request.PathAndQuery?.ToLowerInvariant().Contains(normalized) ?? false) ||
                   (request.Url?.ToLowerInvariant().Contains(normalized) ?? false);
        }
    }
}
