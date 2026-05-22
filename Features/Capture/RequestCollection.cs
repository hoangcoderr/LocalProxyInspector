using System.ComponentModel;
using System.Linq;
using LocalProxyInspector.Models;
using Titanium.Web.Proxy.EventArguments;

namespace LocalProxyInspector.Features.Capture
{
    public sealed class RequestCollection
    {
        private readonly BindingList<RequestInfo> items = new();
        private int nextId = 1;

        public BindingList<RequestInfo> Items => items;

        public int NextId() => nextId++;

        public void Add(RequestInfo requestInfo)
        {
            items.Add(requestInfo);
        }

        public RequestInfo? FindBySession(SessionEventArgs session)
        {
            return items.FirstOrDefault(x => ReferenceEquals(x.Session, session));
        }

        public BindingList<RequestInfo> CreateFilteredSnapshot(string search, string method)
        {
            var filtered = items.Where(r => RequestFilterService.Matches(r, search, method)).ToList();
            return new BindingList<RequestInfo>(filtered);
        }

        public void Reset()
        {
            items.Clear();
            nextId = 1;
        }
    }
}
