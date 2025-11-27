using DocumentRepresentation.Document_Entities;
using System; 
using System.Collections.Generic; 
using System.Linq; 
namespace DocumentRepresentation.Document_Index
{
    /// <summary>
    /// Implements an inverted index, mapping terms to a list of documents in which they appear,
    /// along with their frequency and a calculated score.
    /// </summary>
    public class InvertedIndex
    {
        private readonly Dictionary<string, List<DocumentReference>> _index = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Adds a document's processed representation to the inverted index.
        /// For each keyword in the document, a reference to the document is added or updated in the index.
        /// </summary>
        /// <param name="rep">The DocumentRepresentation object containing processed document data.</param>
        /// <exception cref="ArgumentNullException">Thrown if the provided DocumentRepresentation is null.</exception>
        public void Add(Representation<Token> rep)
        {
            if (rep == null) throw new ArgumentNullException(nameof(rep));

            var total = rep.KeywordFrequencies.Values.Sum();

            foreach (var kv in rep.KeywordFrequencies)
            {
 
                if (!_index.TryGetValue(kv.Key, out var list))
                {
                    list = new List<DocumentReference>();
                    _index[kv.Key] = list;
                }

                list.Add(new DocumentReference
                {
                    DocumentId = rep.Document.Id,
                    FileName = rep.Document.FileName,
                    Frequency = kv.Value,
                    Score = total == 0 ? 0 : (double)kv.Value / total // Avoid division by zero
                });
            }
        }

        /// <summary>
        /// Looks up a given term in the inverted index and returns a list of relevant document references,
        /// ordered by their relevance score in descending order.
        /// </summary>
        /// <param name="term">The term to lookup.</param>
        /// <returns>A read-only list of DocumentReference objects, or an empty list if the term is not found.</returns>
        public IReadOnlyList<DocumentReference> Lookup(string term)
        {
            if (string.IsNullOrWhiteSpace(term)) return Array.Empty<DocumentReference>();

            term = term.ToLowerInvariant();
            return _index.TryGetValue(term, out var list) ?
                   list.OrderByDescending(r => r.Score).ToList() :
                   Array.Empty<DocumentReference>();
        }
    }
}

