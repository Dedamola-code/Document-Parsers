using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentRepresentation.Document_Entities
{
    /// <summary>
    /// Represents a processed view of a document, containing its raw content,
    /// a list of tokens, and keyword frequency counts.
    /// </summary>
    /// <typeparam name="TToken">The type of token used (e.g., Token class).</typeparam>
    public class Representation<TToken>
    {
        /// <summary>
        /// Gets or sets the original Document object.
        /// </summary>
        public Document Document { get; set; }

        /// <summary>
        /// Gets or sets the raw text content extracted from the document.
        /// Initialized as an empty string.
        /// </summary>
        public string RawContent { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the list of processed tokens extracted from the document.
        /// Initialized as an empty list.
        /// </summary>
        public List<TToken> Tokens { get; set; } = new();

        /// <summary>
        /// Gets or sets a dictionary where keys are keywords (token values) and values are their frequencies.
        /// Initialized as an empty dictionary.
        /// </summary>
        public Dictionary<string, int> KeywordFrequencies { get; set; } = new();

        /// <summary>
        /// Gets or sets the metadata associated with the document.
        /// </summary>
        public DocumentMetadata Metadata { get; set; }
    }
}