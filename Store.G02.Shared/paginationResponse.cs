using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Shared
{
    public class paginationResponse<TEntity>
    {
        public paginationResponse(int pagesize, int pageindex, int count, IEnumerable<TEntity> data)
        {
            this.pageindex = pageindex;
            this.pagesize = pagesize;
            this.count = count;
            this.data = data;
        }

        public int pageindex { get; set; }
        public int pagesize {  get; set; }
        public int count { get; set; }
        public IEnumerable<TEntity> data { get; set; }
    }
}
