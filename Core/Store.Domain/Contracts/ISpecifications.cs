using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Contracts
{
    public interface ISpecifications <tentity,tkey> where tentity : BaseEntite<tkey>
    {
         List< Expression<Func<tentity,object>>> includes { get; set; }
         Expression <Func<tentity,bool >>? Criteria { get; set; }
         Expression<Func<tentity,object>>? OrderByDescending { get; set; }
         Expression <Func<tentity,object>>? orderby { get; set; }

        int Take { get; set; }
        int Skip { get; set; }
        bool Ispagination { get; set; }

    }
}
