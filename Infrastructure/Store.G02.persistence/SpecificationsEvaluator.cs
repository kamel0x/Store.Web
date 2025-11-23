using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Store.G02.Domain.Contracts;
using Store.G02.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.persistence
{
    public static class SpecificationsEvaluator
    {
        public static IQueryable<TEntity> GetQuery<TKey, TEntity>(IQueryable<TEntity> iputquery, ISpecifications<TKey, TEntity> spec) where TEntity : BaseEntity<TKey>
        {
            var query = iputquery;
            if (spec.criteria is not null)
                query = query.Where(spec.criteria);
            if (spec.orderby is not null) query = query.OrderBy(spec.orderby);
            else if (spec.orderbyDesc is not null) query = query.OrderByDescending(spec.orderbyDesc);
            if(spec.ispagination)
                query = query.Skip(spec.skip).Take(spec.take);
            query = spec.include.Aggregate(query, (query, IncludeExpression) => query.Include(IncludeExpression));
            return query;
        }
    }
}
