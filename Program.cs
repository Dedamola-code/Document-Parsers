using DocumentRepresentation.Document_Entities;
using DocumentRepresentation.Document_Index;
using DocumentRepresentation.Processing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DocumentRepresentation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.Write("Folder or file to index: ");
            var path = Console.ReadLine()?.Trim('"'); 

            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("No path provided.");
                return;
            }

            var index = new InvertedIndex();

            if (File.Exists(path))
            {
                IndexFile(path, index);
            }
            else if (Directory.Exists(path))
            {
                var supported = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx", ".pdf", ".txt", ".html", ".htm", ".xml"
                };

                var files = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories)
                                     .Where(f => supported.Contains(Path.GetExtension(f)))
                                     .ToList();

                if (files.Count == 0)
                {
                    Console.WriteLine("No supported files found.");
                    return;
                }

                Console.WriteLine($"Found {files.Count} files. Indexing...");
                foreach (var f in files)
                    IndexFile(f, index);
            }
            else
            {
                Console.WriteLine("File or folder not found.");
                return;
            }

            Console.WriteLine("Indexing complete. Search (blank to exit).");
            while (true)
            {
                Console.Write("> ");
                var q = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(q))
                    break;

                var results = index.Lookup(q.Trim());
                if (!results.Any())
                {
                    Console.WriteLine("No results.");
                }
                else
                {
                    foreach (var r in results)
                        Console.WriteLine($"{r.FileName}  freq={r.Frequency}  score={r.Score:F3}");
                }
            }
        }

        private static void IndexFile(string filePath, InvertedIndex index)
        {
            try
            {
                var parser = ParserFactory.GetParser(filePath);

                var doc = new Document
                {
                    FilePath = filePath,
                    FileName = Path.GetFileName(filePath),
                    ContentType = Path.GetExtension(filePath)?.ToLowerInvariant()
                };

                var raw = parser.ExtractText(filePath);
                var meta = parser.ExtractMetadata(filePath) ?? new DocumentMetadata { Title = doc.FileName };

                var rep = DocumentPipelines.DocumentProcessor.BuildRepresentation(doc, raw);
                rep.Metadata = meta;

                index.Add(rep);
                Console.WriteLine($"Indexed: {doc.FileName} (terms={rep.KeywordFrequencies.Count})");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to index {filePath}: {ex.Message}");
            }
        }
    }
}
