using Store.Domain.Contracts;
using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Services.Specifications
{
    public class BaseSpecifications<tentity, tkey> : ISpecifications<tentity, tkey> where tentity : BaseEntite<tkey>
    {
        public List<Expression<Func<tentity, object>>> includes { get; set; } = new List<Expression<Func<tentity, object>>> ();
        public Expression<Func<tentity, bool>>? Criteria { get; set; }
        public Expression<Func<tentity,object>> ? OrderByDescending { get; set; }
        public Expression<Func<tentity,object>> ? orderby { get; set; }
        public int Take { get; set; }
        public int Skip { get; set; }
        public bool Ispagination { get;  set; }

        public BaseSpecifications(Expression<Func<tentity,bool>>? expression)
        {
            Criteria = expression;
        }
        
        
        public void orderbyasnc (Expression<Func<tentity, object>> ? expression )
        {
            orderby=expression;
        }
        public void orderbydesnc(Expression<Func<tentity, object>> ? expression)
        {
            OrderByDescending = expression;
        }
        public void Pagination (int  page, int pageSize)
        {
            Ispagination = true;
            Skip = (page -1)* pageSize;
            Take = pageSize;
        }

    }

}
