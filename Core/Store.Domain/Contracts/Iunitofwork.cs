using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Contracts
{
    public interface Iunitofwork
    {
        IGenerciRebositorey<tkey, tentity> generciRebositorey<tkey, tentity>() where tentity : BaseEntite<tkey>;
        Task<int> savechanges();
    }
}
