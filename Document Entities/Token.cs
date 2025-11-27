using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentRepresentation.Document_Entities
{
    /// <summary>
    /// Represents a token (word or significant unit) extracted from document content.
    /// </summary>
    public class Token
    {
        /// <summary>
        /// Gets or sets the string value of the token.
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the positional index of the token within the document's text.
        /// </summary>
        public int Position { get; set; }
    }
}
