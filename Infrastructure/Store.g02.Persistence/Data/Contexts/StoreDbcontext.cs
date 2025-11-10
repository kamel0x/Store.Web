using Microsoft.EntityFrameworkCore;
using Store.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Persistence.Data.Contexts
{
    public class StoreDbcontext : DbContext
    {
       public StoreDbcontext(DbContextOptions<StoreDbcontext> options ) : base( options ) { }
        

        public DbSet<Product>products { get; set; }
        public DbSet<ProductBrand>Brand { get; set; }
        public DbSet<ProductType> Types { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ModelBuilder modelBuilder1 = modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }


    }
}
