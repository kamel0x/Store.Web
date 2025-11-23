using Microsoft.EntityFrameworkCore;
using Store.G02.Domain.Contracts;
using Store.G02.Domain.Entities;
using Store.G02.Domain.Entities.Products;
using Store.G02.persistence.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.persistence.Repositories
{
    public class GenericRepo<TKey, TEntity>(StoreDbContext _cont) : IGenericRepo<TKey, TEntity> where TEntity : BaseEntity<TKey>
    {
        public async Task<IEnumerable<TEntity>> GetAllAsync(bool tracker = false)
        {
            if (typeof(TEntity) == typeof(Product))
            {
                return tracker ?
                    await _cont.Products.Include(p => p.Brand).Include(p => p.Type).ToListAsync() as IEnumerable<TEntity>
                  : await _cont.Products.Include(p => p.Brand).Include(p => p.Type).AsNoTracking().ToListAsync() as IEnumerable<TEntity>;
            }
            return tracker ?
                await _cont.Set<TEntity>().ToListAsync() :
                await _cont.Set<TEntity>().AsNoTracking().ToListAsync();
        }
        public async Task<TEntity?> GetAsync(TKey key)
        {
            if (typeof(TEntity) == typeof(Product))
                return await _cont.Products.Include(p => p.Brand).Include(p => p.Type).FirstOrDefaultAsync(p => p.Id == key as int?) as TEntity;
            return await _cont.Set<TEntity>().FindAsync(key); 
        }
        public async Task AddAsync(TEntity entity)
        {
            await _cont.AddAsync(entity);
        }

        public void Update(TEntity entity)
        {
            _cont.Update(entity);
        }
        public void Delete(TEntity entity)
        {
            _cont.Remove(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TKey, TEntity> spec, bool tracker = false)
        {
            return await ApplySpec(spec).ToListAsync();
        }

        public async Task<TEntity?> GetAsync(ISpecifications<TKey, TEntity> spec)
        {
            return await ApplySpec(spec).FirstOrDefaultAsync();
        }
        public async Task<int> CountAsync(ISpecifications<TKey, TEntity> spec)
        {
            return await ApplySpec(spec).CountAsync();
        }
        private IQueryable<TEntity> ApplySpec(ISpecifications<TKey, TEntity> spec)
        {
            return SpecificationsEvaluator.GetQuery(_cont.Set<TEntity>(), spec);
        }

    }
}
