using Microsoft.EntityFrameworkCore;
using Store.Domain.Contracts;
using Store.Domain.Entities;
using Store.Domain.Entities.Products;
using Store.g02.Persistence.Data.Contexts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Persistence.Repositories
{
    public class GenericRebositorey<tkey, tentity>(StoreDbcontext _context) : IGenerciRebositorey<tkey, tentity> where tentity : BaseEntite<tkey>
    {

        public async Task<IEnumerable<tentity>?> GetAllAsync(bool changeTracker = false)
        {
            if (typeof(tentity) == typeof(Product))
            {
                return changeTracker ?
                    await _context.products.Include(P => P.Brand).Include(P => P.Type).ToListAsync() as IEnumerable<tentity>
                    : await _context.products.Include(P => P.Brand).Include(P => P.Type).AsNoTracking().ToListAsync() as IEnumerable<tentity>;
            }

            return changeTracker ?
                await _context.Set<tentity>().ToListAsync()
                : await _context.Set<tentity>().AsNoTracking().ToListAsync();
        }
        public async Task addasync(tentity entity)
        {
           await _context.Set<tentity>().AddAsync(entity);
        }

        public async Task<tentity?> GetAsync(tkey key)
        {
            if (typeof(tentity) == typeof(Product))
            {
                
                if (key is int id)
                {
                    var product = await _context.products
                        .Include(p => p.Brand)
                        .Include(p => p.Type)
                        .FirstOrDefaultAsync(p => p.Id == id);

                    return product as tentity;
                }

                return default(tentity); 
            }

            return await _context.Set<tentity>().FindAsync(key);
        }


        public void remove(tentity entity)
        {
           _context.Remove(entity);
        }

        public void update(tentity entity)
        {
            _context.Update(entity);
        }

        public async Task<IEnumerable<tentity>> GetAllAsync(ISpecifications<tentity, tkey> spec)
        {
           return await SpecificationEvaluator.Getquery(_context.Set<tentity>(), spec).ToListAsync();

        }

        public async Task<tentity?> GetAsync(ISpecifications<tentity, tkey> spec)
        {
          return await SpecificationEvaluator.Getquery(_context.Set<tentity>(),spec).FirstOrDefaultAsync();
        }

        public async Task<int> GetCount(ISpecifications<tentity, tkey> spec)
        {
            return await SpecificationEvaluator.Getquery(_context.Set<tentity>(),spec).CountAsync();
        }
    }
}
