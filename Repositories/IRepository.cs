using System.Collections.Generic;

namespace TaskProjectTracker.Repositories
{
    /// <summary>
    /// Generic repository interface
    /// Demonstrates Interface Segregation and Dependency Inversion principles
    /// Abstracts data access operations
    /// </summary>
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// Adds a new item to the repository
        /// </summary>
        void Add(T item);

        /// <summary>
        /// Updates an existing item in the repository
        /// </summary>
        void Update(T item);

        /// <summary>
        /// Deletes an item from the repository by ID
        /// </summary>
        bool Delete(string id);

        /// <summary>
        /// Retrieves an item by its ID
        /// </summary>
        T? GetById(string id);

        /// <summary>
        /// Retrieves all items from the repository
        /// </summary>
        List<T> GetAll();

        /// <summary>
        /// Persists changes to storage
        /// </summary>
        void SaveChanges();

        /// <summary>
        /// Gets the count of items in the repository
        /// </summary>
        int Count();
    }
}
