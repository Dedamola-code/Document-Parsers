using DocumentRepresentation.Document_Entities;
using DocumentRepresentation.Document_Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace DocumentRepresentation.Parsers
{
    /// <summary>
    /// Parsers pdf files
    /// </summary>
    public class PdfParser : IDocumentParser
    {
        /// <summary>
        /// Extract texts from pdf
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public string ExtractText(string filePath)
        {
            var sb = new StringBuilder();
            using var pdf = PdfDocument.Open(filePath);
            foreach (Page page in pdf.GetPages())
                sb.AppendLine(page.Text);
            return sb.ToString();
        }
        /// <summary>
        /// Extracts metadata from pdf
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public DocumentMetadata ExtractMetadata(string filePath)
        {
            var fi = new FileInfo(filePath);
            return new DocumentMetadata
            {
                Title = Path.GetFileNameWithoutExtension(filePath),
                CreatedDate = fi.CreationTime,
                ModifiedDate = fi.LastWriteTime,
                FileSize = fi.Length,
                ContentType = "application/pdf"
            };
        }
    }
}
