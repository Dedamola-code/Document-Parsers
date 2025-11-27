using DocumentRepresentation.Document_Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DocumentRepresentation.OldFilesConverters;
using DocumentRepresentation.Document_Entities;

namespace DocumentRepresentation.Parsers
{
    /// <summary>
    /// Parsing ppt files
    /// </summary>
    public class PptParser : IDocumentParser
    {
        /// <summary>
        /// Extracts text
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public string ExtractText(string filePath)
        {
            var modern = OldFilesConverter.ConvertToModernFormat(filePath);
            return new PptxParser().ExtractText(modern);
        }
        /// <summary>
        /// Extracts metadata
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public DocumentMetadata ExtractMetadata(string filePath)
        {
            var modern = OldFilesConverter.ConvertToModernFormat(filePath);
            return new PptxParser().ExtractMetadata(modern);
        }
    }
}
