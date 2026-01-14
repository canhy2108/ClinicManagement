// ClinicManagement.Data/Interfaces/IRepository.cs
using System.Linq.Expressions;
using ClinicManagement.Entities; // Nếu cần các entity cụ thể

namespace ClinicManagement.Data.Interfaces
{
    public interface IRepository<T> where T : class
    {
        // === Basic CRUD ===
        Task<T?> GetByIdAsync(int id, bool tracking = true);
        Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes);
        Task<IEnumerable<T>> GetAllAsync(bool tracking = true);
        Task<T> AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        Task UpdateAsync(T entity);
        Task UpdateRangeAsync(IEnumerable<T> entities);
        Task DeleteAsync(int id);
        Task DeleteAsync(T entity);
        Task DeleteRangeAsync(IEnumerable<T> entities);

        // === Query với Predicate ===
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool tracking = true);
        Task<T?> FirstOrDefaultAsync(
            Expression<Func<T, bool>> predicate,
            params Expression<Func<T, object>>[] includes);

        Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate, bool tracking = true);

        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

        Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(
        int pageIndex = 1,
        int pageSize = 20,
        Expression<Func<T, bool>>? predicate = null,
        Expression<Func<T, object>>? orderBy = null,
        bool ascending = false);

        // === Advanced Query - Filtering, Sorting, Paging ===
        Task<IEnumerable<T>> FindAsync(
            Expression<Func<T, bool>>? predicate = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            int? skip = null,
            int? take = null,
            bool tracking = true,
            params Expression<Func<T, object>>[] includes);

        Task<(IEnumerable<T> Items, int TotalCount)> FindWithPagingAsync(
            Expression<Func<T, bool>>? predicate = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            int pageIndex = 1,
            int pageSize = 10,
            bool tracking = true,
            params Expression<Func<T, object>>[] includes);

        // === Raw Query ===
        IQueryable<T> Query(bool tracking = true);
        IQueryable<T> QueryWithIncludes(params Expression<Func<T, object>>[] includes);
        Task GetTransactionsPagedAsync(int pageIndex, int pageSize, int? medicineId, string? transactionType, DateTime? fromDate, DateTime? toDate, Expression<Func<MedicineTransaction, object>>? orderBy, bool ascending);
        Task GetTransactionsPagedAsync(int pageIndex, int pageSize, int medicineId, object value1, DateTime? fromDate, DateTime? toDate, object value2);
        Task GetTransactionsPagedAsync(int pageIndex, int pageSize, int medicineId, object transactionType, DateTime? fromDate, DateTime? toDate, object orderBy, object ascending);
    }
}