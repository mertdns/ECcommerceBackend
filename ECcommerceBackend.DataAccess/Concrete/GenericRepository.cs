using ECcommerceBackend.DataAccess.Context;
using ECommerceBackend.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerceBackend.DataAccess.Concrete
{
    public class GenericRepository<T>(ECommerceContext context) : IGenericRepository<T> where T : class
    {
        public DbSet<T> table { get => context.Set<T>(); }
        protected readonly ECommerceContext _context = context;

        public virtual async Task<T> Create(T entity)
        {
            await table.AddAsync(entity);
            await context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteById(int id)
        {
            var deletedEntity = await GetById(id);
            table.Remove(deletedEntity);
            await context.SaveChangesAsync();
        }

        public async Task<List<T>> GetAll()
        {
            return await table.ToListAsync();
        }

        public async Task<T> GetById(int id)
        {
            var entity = await table.FindAsync(id);
            return entity;
        }

        public async Task<T> UpdateById(T entity)
        {
            table.Update(entity);
            await context.SaveChangesAsync();
            return entity;
        }
    }
}
