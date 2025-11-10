using Store.Domain.Contracts;
using Store.Domain.Entities;
using Store.g02.Persistence.Data.Contexts;
using Store.g02.Persistence.Repositories;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Persistence
{
    public class Unitofwork (StoreDbcontext _context) : Iunitofwork
    {
        public IGenerciRebositorey<tkey, tentity> generciRebositorey<tkey, tentity>() where tentity : BaseEntite<tkey>
        {
            ConcurrentDictionary <string,object> _rebo = new ConcurrentDictionary <string,object> ();
            return (IGenerciRebositorey <tkey,tentity>) _rebo.GetOrAdd(typeof(tentity).Name, new GenericRebositorey<tkey,tentity>(_context));
        }

        public Task<int> savechanges()
        {
            return _context.SaveChangesAsync();
        }
        
            
        
    }

}
