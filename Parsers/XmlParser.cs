using DocumentRepresentation.Document_Entities;
using DocumentRepresentation.Document_Interface;
using System.Xml.Linq;


namespace DocumentRepresentation.Parsers
{
    /// <summary>
    /// Implements IDocumentParser for XML files, extracting text content and basic file metadata.
    /// </summary>
    public class XmlParser : IDocumentParser
    {
        /// <summary>
        /// Extracts all text nodes from an XML file.
        /// </summary>
        /// <param name="filePath">The path to the XML file.</param>
        /// <returns>A string containing all concatenated text from the XML document.</returns>
        public string ExtractText(string filePath)
        {
            var doc = XDocument.Load(filePath);
            return string.Join(" ", doc.DescendantNodes().OfType<XText>().Select(t => t.Value));
        }

        /// <summary>
        /// Extracts basic metadata for an XML file from its file system properties.
        /// </summary>
        /// <param name="filePath">The path to the XML file.</param>
        /// <returns>A DocumentMetadata object populated with file information.</returns>
        public DocumentMetadata ExtractMetadata(string filePath)
        {
            var fi = new FileInfo(filePath);
            return new DocumentMetadata
            {
                Title = Path.GetFileNameWithoutExtension(filePath),
                CreatedDate = fi.CreationTime,
                ModifiedDate = fi.LastWriteTime,
                FileSize = fi.Length,
                ContentType = "application/xml"
            };
        }
    }
}
