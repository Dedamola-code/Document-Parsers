
using DocumentRepresentation.Document_Entities;
using DocumentRepresentation.Document_Interface;
using DocumentRepresentation.Parsers;
using System;
using System.IO;

namespace DocumentRepresentation
{
    /// <summary>
    /// Factory for selecting the correct parser by file extension.
    /// </summary>
    public static class ParserFactory
    {
        public static IDocumentParser GetParser(string filePath)
        {
            var ext = Path.GetExtension(filePath)?.ToLowerInvariant();

            return ext switch
            {
                ".doc" => new DocParser(),
                ".docx" => new DocxParser(),

                ".ppt" => new PptParser(),
                ".pptx" => new PptxParser(),

                ".xls" => new XlsParser(),
                ".xlsx" => new XlsxParser(),

                ".pdf" => new PdfParser(),
                ".txt" => new TxtParser(),

                ".html" or ".htm" => new HtmlParser(),
                ".xml" => new XmlParser(),

                _ => throw new NotSupportedException($"Unsupported extension: {ext}")
            };
        }
    }
}