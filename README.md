# LocalProxyInspector

LocalProxyInspector is a WinForms HTTP/HTTPS proxy inspector for development and testing.

It helps you inspect requests and responses, intercept traffic, and create local mock responses for API testing.

I created this app because some apps check for debuggers, and this app is not on their blacklist, so it can still work.

## What It Does

- Captures HTTP and HTTPS traffic through a local proxy.
- Shows request and response headers and bodies in real time.
- Lets you intercept and edit requests or responses before forwarding them.
- Supports "Map Local" rules to return custom mock responses.
- Exports captured requests to JSON.

## Requirements

- Windows
- .NET SDK 8 or newer
- Administrator rights are recommended when trusting the root certificate

## How To Run

From the project folder:

```powershell
powershell -ExecutionPolicy Bypass -File .\run-local.ps1
```

If you want to run it manually:

```powershell
dotnet restore -p:RestoreIgnoreFailedSources=true -p:NuGetAudit=false
dotnet run -p:RestoreIgnoreFailedSources=true -p:NuGetAudit=false
```

The `run-local.ps1` script uses the local NuGet cache first to reduce restore failures when network access is unreliable.

## Quick Start

1. Start the proxy from the toolbar.
2. Set your target app or browser proxy to `127.0.0.1:<port>` and keep the app running.
3. Click `Trust Cert` if you want to inspect HTTPS content.
4. Select any row in the request list to view full details.
5. Turn on `Intercept All` if you want to edit traffic before it continues.
6. Right-click a request and choose `Map Local` to create a mock response rule.
7. Use `Export (JSON)` to save captured traffic.

## Project Structure

- `Application/Contracts` - Interfaces that define runtime behavior.
- `Features/Capture` - Request collection and filtering.
- `Features/Export` - Export logic.
- `Features/Formatting` - Body formatting and syntax detection.
- `Forms` - WinForms UI.
- `Models` - Shared data models.
- `Services` - Infrastructure implementation, including the proxy engine.

## Troubleshooting

- `NU1301` during restore:
  - Check network access to `https://api.nuget.org`.
  - Use `run-local.ps1` to prefer the local NuGet cache.
- HTTPS body is empty:
  - Trust the root certificate first.
  - Some apps use certificate pinning or block proxy-based inspection.
- Proxy port is already in use:
  - Change the port in the toolbar and start again.

## Notes

- This tool is intended for legitimate debugging and local testing.
- If you need to inspect a third-party app, make sure you have permission to do so.
