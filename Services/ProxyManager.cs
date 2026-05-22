using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using LocalProxyInspector.Application.Contracts;
using Titanium.Web.Proxy;
using Titanium.Web.Proxy.EventArguments;
using Titanium.Web.Proxy.Http;
using Titanium.Web.Proxy.Models;
using LocalProxyInspector.Models;

namespace LocalProxyInspector.Services
{
    public class ProxyManager : IProxyRuntime
    {
        private readonly ProxyServer proxyServer;
        private ExplicitProxyEndPoint? explicitEndPoint;
        private bool disposed;

        // Async Events that the UI can subscribe to and we can await
        public event Func<object?, SessionEventArgs, Task>? OnBeforeRequestEvent;
        public event Func<object?, SessionEventArgs, Task>? OnBeforeResponseEvent;
        public event Func<object?, (SessionEventArgs Session, MapLocalRule Rule, byte[] ResolvedBody), Task>? OnMapLocalMatchedEvent;

        // Auto-Responder rules
        public List<MapLocalRule> MapLocalRules { get; set; } = new List<MapLocalRule>();

        // Indicates if intercept is currently enabled
        public bool IsInterceptEnabled { get; set; } = false;

        public ProxyManager()
        {
            proxyServer = new ProxyServer(userTrustRootCertificate: true);

            // Tự động bỏ qua lỗi SSL (nếu muốn)
            // proxyServer.ServerCertificateValidationCallback += OnCertificateValidation;
            
            // Subscribing to proxy events
            proxyServer.BeforeRequest += OnRequest;
            proxyServer.BeforeResponse += OnResponse;
            proxyServer.ServerCertificateValidationCallback += OnCertificateValidation;
            proxyServer.ClientCertificateSelectionCallback += OnCertificateSelection;
        }

        public void StartProxy(int port)
        {
            if (disposed)
            {
                throw new ObjectDisposedException(nameof(ProxyManager));
            }

            if (port is < 1 or > 65535)
            {
                throw new ArgumentOutOfRangeException(nameof(port), "Port must be between 1 and 65535.");
            }

            if (proxyServer.ProxyRunning)
            {
                throw new InvalidOperationException("Proxy is already running.");
            }

            try
            {
                explicitEndPoint = new ExplicitProxyEndPoint(IPAddress.Any, port, true);
                
                proxyServer.AddEndPoint(explicitEndPoint);
                proxyServer.Start();
                
                // Set as system proxy so browser traffic routes through it automatically
                proxyServer.SetAsSystemHttpProxy(explicitEndPoint);
                proxyServer.SetAsSystemHttpsProxy(explicitEndPoint);
            }
            catch (Exception ex)
            {
                if (explicitEndPoint != null)
                {
                    try
                    {
                        proxyServer.RemoveEndPoint(explicitEndPoint);
                    }
                    catch
                    {
                        // ignore cleanup failure, original error is more relevant
                    }
                    finally
                    {
                        explicitEndPoint = null;
                    }
                }

                throw new Exception($"Failed to start proxy on port {port}: {ex.Message}", ex);
            }
        }

        public void StopProxy()
        {
            try
            {
                if (proxyServer.ProxyRunning)
                {
                    // Best effort: restore system proxy no matter how stop goes.
                    try
                    {
                        proxyServer.RestoreOriginalProxySettings();
                    }
                    catch
                    {
                        // ignore and keep stopping
                    }

                    proxyServer.Stop();
                    explicitEndPoint = null;
                }
            }
            catch (Exception)
            {
                // Ignore errors during stop
            }
        }

        public bool InstallRootCertificate()
        {
            // By default Titanium will try to install when starting HTTPS endpoint
            // But we can trigger it manually for the CertGuide UI
            if (proxyServer.CertificateManager.RootCertificate == null)
            {
                proxyServer.CertificateManager.CreateRootCertificate();
            }
            proxyServer.CertificateManager.TrustRootCertificate(true);
            return true;
        }
        
        public string GetRootCertificatePath()
        {
            return proxyServer.CertificateManager.RootCertificate?.Thumbprint ?? "Not Generated";
        }

        public void EnsureRootCertificateIsTrusted()
        {
            // Triggers UAC prompt if not trusted
            proxyServer.CertificateManager.TrustRootCertificate(true);
        }

        private async Task OnRequest(object sender, SessionEventArgs e)
        {
            // Always raise the event first so every request is logged in the UI table.
            // Await it so the UI has a chance to process/block if needed.
            if (OnBeforeRequestEvent != null)
            {
                await OnBeforeRequestEvent.Invoke(this, e);
            }

            // Auto Responder (Map Local) check
            if (MapLocalRules.Count > 0)
            {
                var req = e.HttpClient.Request;
                foreach (var rule in MapLocalRules)
                {
                    if (rule.IsActive &&
                        string.Equals(req.Method, rule.Method, StringComparison.OrdinalIgnoreCase) &&
                        IsRuleUrlMatch(req.Url, rule.Url))
                    {
                        // Build header dictionary from rule's ResponseHeaders with Placeholder support
                        var responseHeaders = new Dictionary<string, Titanium.Web.Proxy.Models.HttpHeader>();
                        foreach (var header in rule.ResponseHeaders)
                        {
                            if (!string.IsNullOrEmpty(header.Key))
                            {
                                string resolvedValue = ResolvePlaceholders(header.Value, e);
                                responseHeaders[header.Key] = new Titanium.Web.Proxy.Models.HttpHeader(header.Key, resolvedValue);
                            }
                        }

                        // Ensure Content-Type is set
                        if (!responseHeaders.ContainsKey("Content-Type") && !string.IsNullOrEmpty(rule.ResponseContentType))
                        {
                            responseHeaders["Content-Type"] = new Titanium.Web.Proxy.Models.HttpHeader("Content-Type", rule.ResponseContentType);
                        }

                        // Resolve placeholders in the body as well
                        byte[] finalBody = rule.ResponseBody ?? Array.Empty<byte>();
                        if (finalBody.Length > 0)
                        {
                            string bodyStr = System.Text.Encoding.UTF8.GetString(finalBody);
                            if (bodyStr.Contains("{{"))
                            {
                                string resolvedBody = ResolvePlaceholders(bodyStr, e);
                                finalBody = System.Text.Encoding.UTF8.GetBytes(resolvedBody);
                            }
                        }

                        e.GenericResponse(finalBody, (HttpStatusCode)rule.ResponseStatusCode, responseHeaders);

                        // Notify UI
                        if (OnMapLocalMatchedEvent != null)
                        {
                            await OnMapLocalMatchedEvent.Invoke(this, (e, rule, finalBody));
                        }
                        return;
                    }
                }
            }
        }

        private string ResolvePlaceholders(string template, SessionEventArgs e)
        {
            if (string.IsNullOrEmpty(template) || !template.Contains("{{"))
                return template;

            string result = template;
            var req = e.HttpClient.Request;

            // 1. Resolve Headers: {{request.headers.Header-Name}}
            // Using a simple loop for basic placeholders
            while (result.Contains("{{request.headers."))
            {
                int start = result.IndexOf("{{request.headers.");
                int end = result.IndexOf("}}", start);
                if (end == -1) break;

                string fullToken = result.Substring(start, end - start + 2);
                string headerName = result.Substring(start + 18, end - (start + 18));
                
                string? headerValue = req.Headers.GetFirstHeader(headerName)?.Value ?? "";
                result = result.Replace(fullToken, headerValue);
            }

            // 2. Resolve URL/Method
            result = result.Replace("{{request.url}}", req.Url ?? "");
            result = result.Replace("{{request.method}}", req.Method ?? "");

            return result;
        }

        private static bool IsRuleUrlMatch(string? requestUrl, string? ruleUrl)
        {
            if (string.IsNullOrWhiteSpace(requestUrl) || string.IsNullOrWhiteSpace(ruleUrl))
            {
                return false;
            }

            string req = requestUrl.Trim();
            string rule = ruleUrl.Trim();

            if (Uri.TryCreate(req, UriKind.Absolute, out var reqUri))
            {
                if (Uri.TryCreate(rule, UriKind.Absolute, out var ruleUri))
                {
                    return Uri.Compare(reqUri, ruleUri, UriComponents.SchemeAndServer | UriComponents.PathAndQuery, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) == 0;
                }

                if (rule.StartsWith("/", StringComparison.Ordinal))
                {
                    return string.Equals(reqUri.PathAndQuery, rule, StringComparison.OrdinalIgnoreCase);
                }

                return reqUri.PathAndQuery.Contains(rule, StringComparison.OrdinalIgnoreCase);
            }

            return string.Equals(req, rule, StringComparison.OrdinalIgnoreCase);
        }

        private async Task OnResponse(object sender, SessionEventArgs e)
        {
            // Raise the event for the UI and await it
            if (OnBeforeResponseEvent != null)
            {
                await OnBeforeResponseEvent.Invoke(this, e);
            }
        }

        // Return true to accept the certificate
        private Task OnCertificateValidation(object sender, CertificateValidationEventArgs e)
        {
            e.IsValid = true;
            return Task.CompletedTask;
        }

        // Return client certificate (if needed)
        private Task OnCertificateSelection(object sender, CertificateSelectionEventArgs e)
        {
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            StopProxy();
            proxyServer.BeforeRequest -= OnRequest;
            proxyServer.BeforeResponse -= OnResponse;
            proxyServer.ServerCertificateValidationCallback -= OnCertificateValidation;
            proxyServer.ClientCertificateSelectionCallback -= OnCertificateSelection;
            proxyServer.Dispose();
        }
    }
}
