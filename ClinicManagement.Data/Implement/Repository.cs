using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using ClinicManagement.Data.Interfaces;
using ClinicManagement.Entities;

namespace ClinicManagement.Data.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ClinicDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(ClinicDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = _context.Set<T>();
        }



        public async Task<T?> GetByIdAsync(int id, bool tracking = true)
        {
            // Giả định tất cả entity đều có property tên [EntityName]Id
            // Ví dụ: Role → RoleId, User → UserId, Medicine → MedicineId...

            var entityTypeName = typeof(T).Name; // "Role", "User", "Medicine"...
            var pkPropertyName = entityTypeName + "Id"; // "RoleId", "UserId"...

            var parameter = Expression.Parameter(typeof(T), "e");
            var property = Expression.PropertyOrField(parameter, pkPropertyName);
            var constant = Expression.Constant(id);
            var body = Expression.Equal(property, constant);
            var lambda = Expression.Lambda<Func<T, bool>>(body, parameter);

            var query = tracking ? _dbSet : _dbSet.AsNoTracking();
            return await query.FirstOrDefaultAsync(lambda);
        }

        public virtual async Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
        {
            var query = ApplyIncludes(_dbSet, includes);
            return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id ||
                                                        EF.Property<int>(e, $"{typeof(T).Name}Id") == id);
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync(bool tracking = true)
        {
            return await (tracking ? _dbSet.ToListAsync() : _dbSet.AsNoTracking().ToListAsync());
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task AddRangeAsync(IEnumerable<T> entities)
        {
            await _dbSet.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }

        public virtual async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task UpdateRangeAsync(IEnumerable<T> entities)
        {
            _dbSet.UpdateRange(entities);
            await _context.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public virtual async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task DeleteRangeAsync(IEnumerable<T> entities)
        {
            _dbSet.RemoveRange(entities);
            await _context.SaveChangesAsync();
        }

        public virtual async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool tracking = true)
        {
            var query = tracking ? _dbSet : _dbSet.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate);
        }

        public virtual async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
        {
            var query = ApplyIncludes(_dbSet, includes);
            return await query.FirstOrDefaultAsync(predicate);
        }

        public virtual async Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate, bool tracking = true)
        {
            var query = tracking ? _dbSet : _dbSet.AsNoTracking();
            return await query.SingleOrDefaultAsync(predicate);
        }

        public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AnyAsync(predicate);
        }

        public virtual async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        {
            return predicate == null ? await _dbSet.CountAsync() : await _dbSet.CountAsync(predicate);
        }

        public virtual async Task<IEnumerable<T>> FindAsync(
            Expression<Func<T, bool>>? predicate = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            int? skip = null,
            int? take = null,
            bool tracking = true,
            params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = tracking ? _dbSet : _dbSet.AsNoTracking();

            query = ApplyIncludes(query, includes);

            if (predicate != null)
                query = query.Where(predicate);

            if (orderBy != null)
                query = orderBy(query);

            if (skip.HasValue)
                query = query.Skip(skip.Value);

            if (take.HasValue)
                query = query.Take(take.Value);

            return await query.ToListAsync();
        }

        public virtual async Task<(IEnumerable<T> Items, int TotalCount)> FindWithPagingAsync(
            Expression<Func<T, bool>>? predicate = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            int pageIndex = 1,
            int pageSize = 10,
            bool tracking = true,
            params Expression<Func<T, object>>[] includes)
        {
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;

            IQueryable<T> query = tracking ? _dbSet : _dbSet.AsNoTracking();
            query = ApplyIncludes(query, includes);

            int totalCount = predicate == null ? await _dbSet.CountAsync() : await _dbSet.CountAsync(predicate);

            if (predicate != null)
                query = query.Where(predicate);

            if (orderBy != null)
                query = orderBy(query);

            var items = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public virtual IQueryable<T> Query(bool tracking = true)
        {
            return tracking ? _dbSet : _dbSet.AsNoTracking();
        }

        public virtual IQueryable<T> QueryWithIncludes(params Expression<Func<T, object>>[] includes)
        {
            return ApplyIncludes(_dbSet, includes);
        }

        // Helper method để áp dụng nhiều Include
        private static IQueryable<T> ApplyIncludes(IQueryable<T> query, Expression<Func<T, object>>[] includes)
        {
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }
            return query;
        }

        public Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(int pageIndex = 1, int pageSize = 20, Expression<Func<T, bool>>? predicate = null, Expression<Func<T, object>>? orderBy = null, bool ascending = false)
        {
            throw new NotImplementedException();
        }

        public Task GetTransactionsPagedAsync(int pageIndex, int pageSize, int? medicineId, string? transactionType, DateTime? fromDate, DateTime? toDate, Expression<Func<MedicineTransaction, object>>? orderBy, bool ascending)
        {
            throw new NotImplementedException();
        }

        public Task GetTransactionsPagedAsync(int pageIndex, int pageSize, int medicineId, object value1, DateTime? fromDate, DateTime? toDate, object value2)
        {
            throw new NotImplementedException();
        }

        public Task GetTransactionsPagedAsync(int pageIndex, int pageSize, int medicineId, object transactionType, DateTime? fromDate, DateTime? toDate, object orderBy, object ascending)
        {
            throw new NotImplementedException();
        }
    }
}