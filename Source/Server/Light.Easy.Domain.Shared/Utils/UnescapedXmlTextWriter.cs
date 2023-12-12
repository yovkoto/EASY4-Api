namespace Light.Easy.Domain.Shared.Utils
{
    using System.IO;
    using System.Xml;

    public class UnescapedXmlTextWriter : XmlTextWriter
    {
        public UnescapedXmlTextWriter(TextWriter writer)
            : base(writer)
        {
        }

        public override void WriteString(string text)
        {
            if (text.Contains("&#196;") || text.Contains("&#214;") || text.Contains("&#220;") ||
                text.Contains("&#228;") || text.Contains("&#246;") || text.Contains("&#252;"))
            {
                // Write raw HTML codes without escaping
                this.WriteRaw(text);
            }
            else
            {
                // Use default behavior for other text
                base.WriteString(text);
            }
        }
    }

}
