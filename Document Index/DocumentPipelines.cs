using DocumentRepresentation.Document_Entities; 
using System; 
using System.Collections.Generic;
using System.Linq; 
using System.Text.RegularExpressions; 

namespace DocumentRepresentation.Processing 
{

    /// <summary>
    /// Defines the contract for a tokenizer, which breaks down text content into individual tokens.
    /// </summary>
    /// <typeparam name="TToken">The type of token to be returned.</typeparam>
    public interface ITokenizer<TToken>
    {
        IReadOnlyList<TToken> Tokenize(string content);
    }

    /// <summary>
    /// Defines the contract for a stop word service, which identifies common words to be ignored in indexing.
    /// </summary>
    public interface IStopWordService
    {
        bool IsStopWord(string term);
    }

    /// <summary>
    /// Defines the contract for a stemmer, which reduces words to their root or base form.
    /// </summary>
    public interface IStemmer
    {
        string Stem(string term);
    }

    /// <summary>
    /// Provides default implementations for tokenization, stop word filtering, and stemming.
    /// </summary>
    public class DocumentPipelines
    {
        /// <summary>
        /// A default tokenizer that extracts words (alphanumeric, apostrophes, hyphens) and converts them to lowercase.
        /// </summary>
        public class DefaultTokenizer : ITokenizer<Token>
        {
            /// <summary>
            /// Tokenizes the given content into a list of Token objects.
            /// </summary>
            /// <param name="content">The text content to tokenize.</param>
            /// <returns>A read-only list of Token objects.</returns>
            public IReadOnlyList<Token> Tokenize(string content)
            {
                if (string.IsNullOrWhiteSpace(content)) return Array.Empty<Token>();

                var matches = Regex.Matches(content, @"[A-Za-z0-9'\-]+");

                return matches.Cast<Match>() 
                              .Select((m, i) => new Token { Value = m.Value.ToLowerInvariant(), Position = i })
                              .ToArray();
            }
        }

        /// <summary>
        /// A default stop word service that uses a predefined set of common English stop words.
        /// </summary>
        public class DefaultStopWordService : IStopWordService
        {
            private static readonly HashSet<string> _stop = new(StringComparer.OrdinalIgnoreCase)
            {
                "a","an","the","and","or","but","in","on","at","to","for","with","by","of","is","are","was","were","be","been","this","that",
                "as", "from", "he", "she", "it", "they", "them", "us", "we", "you", "your", "his", "her", "its", "their", "my", "our",
                "I", "me", "him", "can", "will", "would", "should", "could", "may", "might", "must", "have", "has", "had", "do", "does", "did",
                "not", "no", "yes", "up", "down", "out", "about", "above", "below", "between", "among", "through", "during", "before", "after",
                "against", "around", "without", "within", "then", "than", "there", "when", "where", "why", "how", "all", "any", "both", "each",
                "few", "more", "most", "other", "some", "such", "no", "nor", "only", "own", "same", "so", "too", "very", "s", "t", "can", "just",
                "don", "should", "now"
            };

            /// <summary>
            /// Checks if a given term is a stop word.
            /// </summary>
            /// <param name="term">The term to check.</param>
            /// <returns>True if the term is a stop word; otherwise, false.</returns>
            public bool IsStopWord(string term) => _stop.Contains(term);
        }

        /// <summary>
        /// A simple stemmer that removes common suffixes like "ing", "ed", and "s".
        /// </summary>
        public class SimpleStemmer : IStemmer
        {
            /// <summary>
            /// Stems a given term to its root form.
            /// </summary>
            /// <param name="term">The term to stem.</param>
            /// <returns>The stemmed term.</returns>
            public string Stem(string term)
            {
                if (string.IsNullOrEmpty(term)) return term;
                if (term.Length > 4 && term.EndsWith("ing", StringComparison.OrdinalIgnoreCase)) return term[..^3];
                if (term.Length > 3 && term.EndsWith("ed", StringComparison.OrdinalIgnoreCase)) return term[..^2];
                if (term.Length > 2 && term.EndsWith("s", StringComparison.OrdinalIgnoreCase)) return term[..^1];
                return term;
            }
        }

        /// <summary>
        /// A static utility class to process documents into a structured DocumentRepresentation.
        /// It integrates tokenization, stop word removal, and stemming.
        /// </summary>
        public static class DocumentProcessor
        {
            private static readonly ITokenizer<Token> _tokenizer = new DefaultTokenizer();
            private static readonly IStopWordService _stop = new DefaultStopWordService();
            private static readonly IStemmer _stem = new SimpleStemmer();

            /// <summary>
            /// Builds a DocumentRepresentation for a given document and its raw text content.
            /// The process includes normalization, tokenization, stop word filtering, stemming,
            /// and keyword frequency calculation.
            /// </summary>
            /// <param name="doc">The Document entity.</param>
            /// <param name="rawText">The raw text content extracted from the document.</param>
            /// <returns>A DocumentRepresentation object containing the processed data.</returns>
            public static Representation<Token> BuildRepresentation(Document doc, string rawText)
            {
                var rep = new Representation<Token> { Document = doc, RawContent = rawText ?? string.Empty };

     
                var text = Regex.Replace(rep.RawContent, @"[^\w\s'\-]", " ");
                text = Regex.Replace(text, @"\s+", " ").Trim().ToLowerInvariant();
                rep.RawContent = text;

           
                var tokens = _tokenizer.Tokenize(text).Where(t => t.Value.Length >= 2).ToList();

                rep.Tokens = tokens
                    .Where(t => !_stop.IsStopWord(t.Value)) 
                    .Select(t => { t.Value = _stem.Stem(t.Value); return t; }) 
                    .ToList();

                rep.KeywordFrequencies = rep.Tokens.GroupBy(t => t.Value)
                                                    .ToDictionary(g => g.Key, g => g.Count());

                return rep;
            }
        }
    }
}

