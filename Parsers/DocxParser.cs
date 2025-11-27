using DocumentRepresentation.Document_Entities;
using DocumentRepresentation.Document_Interface;
using NPOI.XWPF.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentRepresentation.Parsers
{
    /// <summary>
    /// Parsers the docx file
    /// </summary>
    public class DocxParser : IDocumentParser
    {
        /// <summary>
        /// Extract text from docx file
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns>Returns the extracted texts</returns>
        public string ExtractText(string filePath)
        {
            using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            var doc = new XWPFDocument(fs);
            var sb = new StringBuilder();
            foreach (var p in doc.Paragraphs)
                sb.AppendLine(p.Text);
            foreach (var t in doc.Tables.SelectMany(tbl => tbl.Rows).SelectMany(r => r.GetTableCells()))
                sb.AppendLine(t.GetText());
            return sb.ToString();
        }
        /// <summary>
        /// Extract metadat from Docx file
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
                ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
            };
        }
    }
}
