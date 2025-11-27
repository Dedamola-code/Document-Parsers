using DocumentRepresentation.Document_Entities;
using DocumentRepresentation.Document_Interface;
using GemBox.Spreadsheet;
using System;
using System.IO;
using System.Text;

namespace DocumentRepresentation.Parsers
{
    /// <summary>
    /// Implements IDocumentParser for XLSX files, extracting text content from all sheets and basic file metadata.
    /// </summary>
    public class XlsxParser : IDocumentParser
    {
        public XlsxParser()
        {

            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
        }

        /// <summary>
        /// Extracts all text from an XLSX spreadsheet, iterating through all sheets, rows, and cells.
        /// </summary>
        public string ExtractText(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            var sb = new StringBuilder();
            var workbook = ExcelFile.Load(filePath);

            foreach (var sheet in workbook.Worksheets)
            {
                foreach (var row in sheet.Rows)
                {
                    foreach (var cell in row.AllocatedCells)
                    {
                        if (cell.Value != null)
                            sb.Append(cell.Value.ToString()).Append(' ');
                    }
                    sb.AppendLine();
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// Extracts basic metadata for an XLSX file from its file system properties.
        /// </summary>
        public DocumentMetadata ExtractMetadata(string filePath)
        {
            var fi = new FileInfo(filePath);
            return new DocumentMetadata
            {
                Title = Path.GetFileNameWithoutExtension(filePath),
                CreatedDate = fi.CreationTime,
                ModifiedDate = fi.LastWriteTime,
                FileSize = fi.Length,
                ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            };
        }
    }
}
