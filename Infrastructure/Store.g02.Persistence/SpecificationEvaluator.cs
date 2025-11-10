using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Store.Domain.Contracts;
using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Persistence
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<tentity> Getquery<tentity, tkey>(IQueryable<tentity> inputQuery, ISpecifications<tentity,tkey> spec) where tentity : BaseEntite<tkey>
        {
            var query = inputQuery;
            if (spec.Criteria is not null)
            {
                query =query.Where(spec.Criteria);
            }
            if (spec.OrderByDescending is not null)
            {
                query = query.OrderBy(spec.orderby);
            }
            else
            {
                query= query.OrderByDescending(spec.OrderByDescending);
            }
            if (spec .Ispagination)
            {
                query = query.Skip(spec.Skip).Take(spec.Take);
            }

            query = spec.includes.Aggregate(inputQuery , (p,q)=>inputQuery.Include(q));
            return query;
        }
    }
}
