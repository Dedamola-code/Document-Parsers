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
    /// Converts Doc files into Docx and parsers it
    /// </summary>
    public class DocParser : IDocumentParser
    {
        /// <summary>
        /// Extract the texts from the doc file
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns>Returns the extracted texts</returns>
        public string ExtractText(string filePath)
        {
            var modern = OldFilesConverter.ConvertToModernFormat(filePath);
            return new DocxParser().ExtractText(modern);
        }

        /// <summary>
        /// Extracts the metadata from doc file
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns>returns the extracted metadata </returns>
        public DocumentMetadata ExtractMetadata(string filePath)
        {
            var modern = OldFilesConverter.ConvertToModernFormat(filePath);
            return new DocxParser().ExtractMetadata(modern);
        }
    }
} 

