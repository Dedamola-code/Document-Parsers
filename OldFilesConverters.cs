using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using GemBox.Document;
using GemBox.Spreadsheet;
using GemBox.Presentation;

namespace DocumentRepresentation
{
    /// <summary>
    /// Converts legacy Office formats (.doc, .xls, .ppt) to modern Open XML formats.
    /// Uses GemBox libraries; replace the FREE-LIMITED-KEY with your license key for production.
    /// </summary>
    public static class OldFilesConverters
    {
        public static class OldFilesConverter
        {
            static OldFilesConverter()
            {
                GemBox.Document.ComponentInfo.SetLicense("FREE-LIMITED-KEY");
                SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
                GemBox.Presentation.ComponentInfo.SetLicense("FREE-LIMITED-KEY");
            }

            public static string ConvertToModernFormat(string inputFilePath)
            {
                if (string.IsNullOrEmpty(inputFilePath))
                    throw new ArgumentNullException(nameof(inputFilePath));
                if (!File.Exists(inputFilePath))
                    throw new FileNotFoundException(inputFilePath);

                var ext = Path.GetExtension(inputFilePath).ToLowerInvariant();
                return ext switch
                {
                    ".doc" => ConvertDocToDocx(inputFilePath),
                    ".xls" => ConvertXlsToXlsx(inputFilePath),
                    ".ppt" => ConvertPptToPptx(inputFilePath),
                    _ => inputFilePath
                };
            }

            private static string ConvertDocToDocx(string oldPath)
            {
                var outPath = TempOut(oldPath, ".docx");
                var doc = DocumentModel.Load(oldPath);
                doc.Save(outPath);
                return outPath;
            }

            private static string ConvertXlsToXlsx(string oldPath)
            {
                var outPath = TempOut(oldPath, ".xlsx");
                var wb = ExcelFile.Load(oldPath);
                wb.Save(outPath);
                return outPath;
            }

            private static string ConvertPptToPptx(string oldPath)
            {
                var outPath = TempOut(oldPath, ".pptx");
                var pres = PresentationDocument.Load(oldPath);
                pres.Save(outPath);
                return outPath;
            }

            private static string TempOut(string srcPath, string newExt)
            {
                var name = Path.GetFileNameWithoutExtension(srcPath);
                var file = $"{name}_{Guid.NewGuid():N}{newExt}";
                return Path.Combine(Path.GetTempPath(), file);
            }
        }
    }
}