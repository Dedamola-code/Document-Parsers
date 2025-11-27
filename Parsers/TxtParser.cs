using DocumentRepresentation.Document_Entities;
using DocumentRepresentation.Document_Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text;

namespace DocumentRepresentation.Parsers
{
    /// <summary>
    /// The txt file parser 
    /// </summary>
    public class TxtParser : IDocumentParser
    {
        /// <summary>
        /// Extract text from the .txt file
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public string ExtractText(string filePath) =>
            File.ReadAllText(filePath, Encoding.UTF8);
        /// <summary>
        /// Extract metadata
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
                ContentType = "text/plain"
            };
        }
    }
}
