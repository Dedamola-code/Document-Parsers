using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentRepresentation.Document_Index
{
    /// <summary>
    /// Represents a reference to a document within the inverted index for a specific term.
    /// Includes document ID, file name, term frequency, and a relevance score.
    /// </summary>
    public class DocumentReference
    {
        /// <summary>
        /// Gets or sets the unique identifier of the document.
        /// </summary>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the frequency of the term within this specific document.
        /// </summary>
        public int Frequency { get; set; }

        /// <summary>
        /// Gets or sets the relevance score of this document for the associated term.
        /// This score helps in ranking search results.
        /// </summary>
        public double Score { get; set; }

        /// <summary>
        /// Gets or sets the original file name of the document.
        /// </summary>
        public string FileName { get; set; }
    }
}
