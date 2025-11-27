using DocumentRepresentation.Document_Entities;
using System.Collections.Generic;

namespace DocumentRepresentation.Document_Interface
{
    /// <summary>
    /// Defines the contract for document parsers, specifying methods to extract text and metadata.
    /// </summary>
    public interface IDocumentParser
    {
        /// <summary>
        /// Extracts the plain text content from a given file path.
        /// </summary>
        /// <param name="filePath">The path to the document file.</param>
        /// <returns>The extracted text content as a string.</returns>
        string ExtractText(string filePath);

        /// <summary>
        /// Extracts metadata (e.g., title, creation date, file size) from a given file path.
        /// </summary>
        /// <param name="filePath">The path to the document file.</param>
        /// <returns>A DocumentMetadata object containing the extracted metadata.</returns>
        DocumentMetadata ExtractMetadata(string filePath);
    }

    /// <summary>
    /// A generic interface for a repository pattern, defining standard CRUD (Create, Read, Update, Delete) operations.
    /// </summary>
    /// <typeparam name="T">The type of entity managed by the repository (must be a class).</typeparam>
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// Adds a new item to the repository.
        /// </summary>
        /// <param name="item">The item to add.</param>
        void Add(T item);

        /// <summary>
        /// Retrieves all items from the repository.
        /// </summary>
        /// <returns>An enumerable collection of all items.</returns>
        IEnumerable<T> GetAll();

        /// <summary>
        /// Finds an item by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the item to find.</param>
        /// <returns>The found item, or null if not found.</returns>
        T FindById(string id);

        /// <summary>
        /// Removes an item from the repository based on its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the item to remove.</param>
        /// <returns>True if the item was successfully removed; otherwise, false.</returns>
        bool Remove(string id);
    }
}