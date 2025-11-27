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
    /// Uses the old file converters to convert xls to xlsx
    /// </summary>
    public class XlsParser : IDocumentParser
    {
        /// <summary>
        /// Extracts the test from the file using the file path
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public string ExtractText(string filePath)
        {
            var modern = OldFilesConverter.ConvertToModernFormat(filePath);
            return new XlsxParser().ExtractText(modern);
        }
        /// <summary>
        /// Extract the metadata into the properties of the file
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public DocumentMetadata ExtractMetadata(string filePath)
        {
            var modern = OldFilesConverter.ConvertToModernFormat(filePath);
            return new XlsxParser().ExtractMetadata(modern);
        }
    }
}