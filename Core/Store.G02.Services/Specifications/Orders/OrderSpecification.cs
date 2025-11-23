using Store.G02.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Services.Specifications.Orders
{
    public class OrderSpecification : BaseSpecifications<Guid, Order>
    {
        public OrderSpecification(Guid id, string useremail) : base(o => o.Id == id && o.UserEmail.ToLower() == useremail.ToLower()) 
        {
            include.Add(o => o.Deliverymethod);
            include.Add(o => o.Items);        
        }
        public OrderSpecification(string useremail) : base(o => o.UserEmail.ToLower() == useremail.ToLower()) 
        {
            include.Add(o => o.Deliverymethod);
            include.Add(o => o.Items);    
            addorderbydesc(o => o.OrderDate);
        }
    }
}
