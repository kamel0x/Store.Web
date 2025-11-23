using AutoMapper;
using Store.G02.Domain.Contracts;
using Store.G02.Domain.Entities.Products;
using Store.G02.Domain.Exceptions;
using Store.G02.Services.Abstractions.Products;
using Store.G02.Services.Specifications;
using Store.G02.Services.Specifications.Products;
using Store.G02.Shared;
using Store.G02.Shared.Dtos.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Services.Products
{
    public class ProductService(IUnitOfWork _uow, IMapper _map) : IProductService
    {
        public async Task<paginationResponse<ProductResponse>>/*<IEnumerable<ProductResponse>>*/ GetAllProductsAsync(productparameters parameters)
        {
            //var spec = new BaseSpecifications<int, Product>(null);
            //spec.include.Add(o => o.Brand);
            //spec.include.Add(o => o.Type);
            var spec = new ProductsBTspec(parameters);
            var products = await _uow.GetRepo<int, Product>().GetAllAsync(spec);
            //var products = await _uow.GetRepo<int, Product>().GetAllAsync();
            var result = _map.Map<IEnumerable<ProductResponse>>(products);
            var speccount = new productcountspec(parameters);
            var count = await _uow.GetRepo<int, Product>().CountAsync(speccount);
            return new paginationResponse<ProductResponse>(parameters.pagesize, parameters.pageindex, count, result);
        }
        public async Task<ProductResponse> GetProductByIdAsync(int id)
        {
            var spec = new ProductsBTspec(id);
            var product = await _uow.GetRepo<int, Product>().GetAsync(spec);
            if (product is null) throw new ProductNotFoundException(id);
            var result = _map.Map<ProductResponse>(product);
            return result;
        }
        public async Task<IEnumerable<BrandTypeResponse>> GetAllBrandsAsync()
        {
            var brand = await _uow.GetRepo<int, ProductBrand>().GetAllAsync();
            var result = _map.Map<IEnumerable<BrandTypeResponse>>(brand);
            return result;
        }


        public async Task<IEnumerable<BrandTypeResponse>> GetAllTypesAsync()
        {
            var type = await _uow.GetRepo<int, ProductType>().GetAllAsync();
            var result = _map.Map<IEnumerable<BrandTypeResponse>>(type);
            return result;
        }

    }
}
