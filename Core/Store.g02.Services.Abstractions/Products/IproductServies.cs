using Store.g02.Shared;
using Store.g02.Shared.Dtos;
using Store.g02.Shared.Dtos.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Services.Abstractions.Products
{
    public interface IproductServies
    {
        Task<PaginationResponse<ProductResponse>>Getall(ProductQueryParameters parameters);
        Task <ProductResponse> Getbyid(int id);
        Task<IEnumerable<BrandResponse>> GEtAllBrands();
        Task <IEnumerable<TypeResponse>> GetALlTypes();
    }
}
