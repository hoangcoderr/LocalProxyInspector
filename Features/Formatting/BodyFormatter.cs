using Newtonsoft.Json;

namespace LocalProxyInspector.Features.Formatting
{
    public sealed class BodyFormatter
    {
        private const int DefaultMaxLength = 1024 * 1024;

        public BodyFormatResult Format(string text, string? contentType, int maxLength = DefaultMaxLength)
        {
            if (string.IsNullOrEmpty(text))
            {
                return new BodyFormatResult(string.Empty, BodySyntax.Plain, false);
            }

            if (text.Length > maxLength)
            {
                string truncated = "[Content too large to format ( > 1MB )]\n" + text.Substring(0, maxLength);
                return new BodyFormatResult(truncated, BodySyntax.Plain, true);
            }

            bool isJson = (contentType != null && contentType.Contains("json")) ||
                          text.TrimStart().StartsWith("{") ||
                          text.TrimStart().StartsWith("[");

            if (isJson)
            {
                try
                {
                    var parsedJson = JsonConvert.DeserializeObject(text);
                    if (parsedJson != null)
                    {
                        return new BodyFormatResult(
                            JsonConvert.SerializeObject(parsedJson, Newtonsoft.Json.Formatting.Indented),
                            BodySyntax.Json,
                            false);
                    }
                }
                catch
                {
                    // Ignore parse errors and fall through to plain text.
                }

                return new BodyFormatResult(text, BodySyntax.Json, false);
            }

            if (contentType != null && (contentType.Contains("xml") || contentType.Contains("html")))
            {
                return new BodyFormatResult(text, BodySyntax.Html, false);
            }

            return new BodyFormatResult(text, BodySyntax.Plain, false);
        }
    }
}
