using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ESignature.DAL.Repository.Interface
{
    public interface IGenericRepository<T> where T : class
    {
        //crud operations  
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
        Task<T?> GetByConditionAsync(Expression<Func<T, bool>> predicate);
        Task<IEnumerable<T>> GetAllByConditionAsync(Expression<Func<T, bool>> predicate);

    }
}
