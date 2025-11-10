using Store.Domain.Entities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Contracts
{
    public interface IGenerciRebositorey <tkey,tentity> where tentity : BaseEntite<tkey>
    {
        Task<IEnumerable<tentity>> GetAllAsync(bool changeTracker = false);
        Task<tentity?> GetAsync(tkey key);
        Task <IEnumerable<tentity>>GetAllAsync(ISpecifications <tentity,tkey> spec);
        Task <tentity?> GetAsync(ISpecifications<tentity,tkey> spec);
        Task<int> GetCount(ISpecifications<tentity,tkey> spec);
        Task addasync (tentity entity);
        void remove(tentity entity);
        void update (tentity entity);

    }
}
