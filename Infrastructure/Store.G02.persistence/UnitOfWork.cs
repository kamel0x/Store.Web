using Store.G02.Domain.Contracts;
using Store.G02.Domain.Entities;
using Store.G02.persistence.Data.Contexts;
using Store.G02.persistence.Repositories;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.persistence
{
    public class UnitOfWork(StoreDbContext _cont) : IUnitOfWork
    {
        private ConcurrentDictionary<string, object> _repo = new ConcurrentDictionary<string, object>(); 
        //private Dictionary<string, object> _repo = new Dictionary<string, object>(); 

        //public IGenericRepo<TKey, TEntity> GetRepo<TKey, TEntity>() where TEntity : BaseEntity<TKey>
        //{
        //    var type = typeof(TEntity).Name;
        //    if(!_repo.ContainsKey(type))
        //    {
        //        var repo = new GenericRepo<TKey, TEntity>(_cont);
        //        _repo.Add(type, repo);
        //    }
        //    return (IGenericRepo<TKey, TEntity>)_repo[type];
        //}
        public IGenericRepo<TKey, TEntity> GetRepo<TKey, TEntity>() where TEntity : BaseEntity<TKey>
        {
            return (IGenericRepo < TKey, TEntity >) _repo.GetOrAdd(typeof(TEntity).Name, new GenericRepo<TKey, TEntity>(_cont));        
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _cont.SaveChangesAsync();
        }
    }
}
