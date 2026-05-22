using System.Collections.Generic;
using System.IO;
using System.Linq;
using LocalProxyInspector.Models;
using Newtonsoft.Json;

namespace LocalProxyInspector.Features.Export
{
    public sealed class RequestExportService
    {
        public void ExportAsJson(string filePath, IEnumerable<RequestInfo> requests)
        {
            var data = requests.Select(r => new
            {
                r.Id,
                r.Method,
                r.Url,
                r.StatusCode,
                r.ContentType,
                r.ResponseTime,
                r.BodySize,
                r.Timestamp
            }).ToList();

            string json = JsonConvert.SerializeObject(data, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(filePath, json);
        }
    }
}
