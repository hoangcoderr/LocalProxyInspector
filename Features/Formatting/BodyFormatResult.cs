namespace LocalProxyInspector.Features.Formatting
{
    public enum BodySyntax
    {
        Plain,
        Json,
        Html
    }

    public sealed class BodyFormatResult
    {
        public BodyFormatResult(string text, BodySyntax syntax, bool isTruncated)
        {
            Text = text;
            Syntax = syntax;
            IsTruncated = isTruncated;
        }

        public string Text { get; }
        public BodySyntax Syntax { get; }
        public bool IsTruncated { get; }
    }
}
