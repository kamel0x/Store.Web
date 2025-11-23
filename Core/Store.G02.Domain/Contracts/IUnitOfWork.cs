using Store.G02.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Domain.Contracts
{
    public interface IUnitOfWork
    {
        IGenericRepo<TKey, TEntity> GetRepo<TKey, TEntity>() where TEntity : BaseEntity<TKey>;
        Task<int> SaveChangesAsync();
    }
}
