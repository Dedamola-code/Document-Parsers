using System; 

namespace DocumentRepresentation.Document_Entities
{
    /// <summary>
    /// Represents the metadata associated with a document.
    /// </summary>
    public class DocumentMetadata
    {
        /// <summary>
        /// Gets or sets the title of the document.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the author of the document (if available).
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets the creation date of the document.
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Gets or sets the last modification date of the document.
        /// </summary>
        public DateTime ModifiedDate { get; set; }

        /// <summary>
        /// Gets or sets the size of the document file in bytes.
        /// </summary>
        public long FileSize { get; set; }

        /// <summary>
        /// Gets or sets the content type (MIME type) of the document.
        /// </summary>
        public string ContentType { get; set; }
    }
}