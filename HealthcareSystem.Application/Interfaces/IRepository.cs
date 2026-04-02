using HealthcareSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace HealthcareSystem.Application.Interfaces
{
    public interface IRepository<T> where T : BaseModel
    {
        // Get All
        Task<IEnumerable<T>> GetAllAsync();

        // Get By Id
        Task<T?> GetByIdAsync(int id);

        // Find (with condition)
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

        // Add
        Task AddAsync(T entity);

        // Add Range
        Task AddRangeAsync(IEnumerable<T> entities);

        // Update
        void Update(T entity);

        // Delete
        void Delete(T entity);

        // Delete by Id
        Task DeleteByIdAsync(int id);

        // Count
        Task<int> CountAsync();
        //Save Changes  
        void SaveChanges();
        // Check Exists
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
    }
}
