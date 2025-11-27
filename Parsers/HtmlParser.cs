using DocumentRepresentation.Document_Entities;
using DocumentRepresentation.Document_Interface;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentRepresentation.Parsers
{
    /// <summary>
    /// Parsers html files
    /// </summary>
    public class HtmlParser : IDocumentParser
    {
        /// <summary>
        /// Extract test from html
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns>Returns the extracted texts</returns>
        public string ExtractText(string filePath)
        {
            var doc = new HtmlDocument();
            doc.Load(filePath);
            doc.DocumentNode.Descendants()
               .Where(n => n.Name == "script" || n.Name == "style")
               .ToList()
               .ForEach(n => n.Remove());
            return doc.DocumentNode.InnerText;
        }
        /// <summary>
        /// Extract the metadata from the html file
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns>Returns the extracted metadata</returns>
        public DocumentMetadata ExtractMetadata(string filePath)
        {
            var fi = new FileInfo(filePath);
            return new DocumentMetadata
            {
                Title = Path.GetFileNameWithoutExtension(filePath),
                CreatedDate = fi.CreationTime,
                ModifiedDate = fi.LastWriteTime,
                FileSize = fi.Length,
                ContentType = "text/html"
            };
        }
    }
}
