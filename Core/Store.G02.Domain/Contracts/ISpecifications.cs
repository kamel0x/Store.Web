using Store.G02.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Domain.Contracts
{
    public interface ISpecifications<Tkey, TEntity> where TEntity : BaseEntity<Tkey>
    {
         List<Expression<Func<TEntity, object>>> include { get; set; }
         Expression<Func<TEntity, bool>>? criteria { get; set; }
        Expression<Func<TEntity, object>>? orderby { get; set; }
        Expression<Func<TEntity, object>>? orderbyDesc { get; set; }
        int skip { get; set; }
        int take { get; set; }
        bool ispagination { get; set; }
    }
}
