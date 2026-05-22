using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LocalProxyInspector.Models;
using Titanium.Web.Proxy.EventArguments;

namespace LocalProxyInspector.Application.Contracts
{
    public interface IProxyRuntime : IDisposable
    {
        event Func<object?, SessionEventArgs, Task>? OnBeforeRequestEvent;
        event Func<object?, SessionEventArgs, Task>? OnBeforeResponseEvent;
        event Func<object?, (SessionEventArgs Session, MapLocalRule Rule, byte[] ResolvedBody), Task>? OnMapLocalMatchedEvent;

        List<MapLocalRule> MapLocalRules { get; set; }
        bool IsInterceptEnabled { get; set; }

        void StartProxy(int port);
        void StopProxy();
        bool InstallRootCertificate();
        string GetRootCertificatePath();
        void EnsureRootCertificateIsTrusted();
    }
}
