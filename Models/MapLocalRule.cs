using System.Collections.Generic;

namespace LocalProxyInspector.Models
{
    public class MapLocalRule
    {
        public string Method { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        
        public int ResponseStatusCode { get; set; } = 200;
        public string ResponseContentType { get; set; } = "application/json";
        public byte[]? ResponseBody { get; set; }
        public List<KeyValuePair<string, string>> ResponseHeaders { get; set; } = new();
    }
}
