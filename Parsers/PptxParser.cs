using DocumentRepresentation.Document_Entities;
using DocumentRepresentation.Document_Interface;
using GemBox.Presentation;
using System;
using System.IO;
using System.Linq;
using System.Text;

namespace DocumentRepresentation.Parsers
{
    /// <summary>
    /// Parses Pptx files to extract text and metadata.
    /// </summary>
    public class PptxParser : IDocumentParser
    {
        /// <summary>
        /// Initailzes the key for GemBox licence
        /// </summary>
        public PptxParser()
        {
            ComponentInfo.SetLicense("FREE-LIMITED-KEY");
        }
        /// <summary>
        /// Extracts all text content from the specified Pptx file.
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        /// <exception cref="FileNotFoundException"></exception>
        public string ExtractText(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            var sb = new StringBuilder();
            var presentation = PresentationDocument.Load(filePath);

            foreach (var slide in presentation.Slides)
            {
                foreach (var shape in slide.Content.Drawings
                    .OfType<Shape>()
                    .Where(s => s.Text != null))
                {
                    foreach (var paragraph in shape.Text.Paragraphs)
                        sb.AppendLine(string.Join(" ", paragraph.Elements
                            .OfType<TextRun>()
                            .Select(tr => tr.Text)));
                }
            }

            return sb.ToString();
        }
        /// <summary>
        /// Extracts metadata from the specified PptxX file.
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
                ContentType = "application/vnd.openxmlformats-officedocument.presentationml.presentation"
            };
        }
    }
}
