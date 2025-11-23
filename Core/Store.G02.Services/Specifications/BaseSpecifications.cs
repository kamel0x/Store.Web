using Store.G02.Domain.Contracts;
using Store.G02.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Services.Specifications
{
    public class BaseSpecifications<TKey, TEntity> : ISpecifications<TKey, TEntity> where TEntity : BaseEntity<TKey>
    {
        public List<Expression<Func<TEntity, object>>> include { get; set; } = new List<Expression<Func<TEntity, object>>>();
        public Expression<Func<TEntity, bool>>? criteria { get; set; }
        public Expression<Func<TEntity, object>>? orderby { get; set; }
        public Expression<Func<TEntity, object>>? orderbyDesc { get; set; }
        public int skip { get; set; }
        public int take { get; set; }
        public bool ispagination { get; set; }

        public BaseSpecifications(Expression<Func<TEntity, bool>>? expression)
        {
            criteria = expression;
        }
        public void applypagination(int pageindex, int pagesize)
        {
            ispagination = true;
            skip = (pageindex - 1) * pagesize;
            take = pagesize;
        }

        public void addorderby(Expression<Func<TEntity, object>>? expression)
        {
            orderby = expression;
        }
        public void addorderbydesc(Expression<Func<TEntity, object>>? expression)
        {
            orderbyDesc = expression;
        }

    }
}
