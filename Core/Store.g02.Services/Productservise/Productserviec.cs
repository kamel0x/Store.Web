using Store.Domain.Contracts;
using Store.Domain.Entities.Products;
using Store.g02.Services.Abstractions.Products;
using Store.g02.Services.ProductServices;
using Store.g02.Shared.Dtos.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Store.g02.Services.Specifications;
using Store.g02.Shared.Dtos;
using Store.g02.Shared;
using Store.Domain.Excaptions.Notfoundexcaption;

namespace  Store.g02.Services.ProductServices

{
    public class Productserviec(Iunitofwork _unitofwork, IMapper _mapper) : IproductServies
    {
        public async Task<PaginationResponse<ProductResponse>> Getall(ProductQueryParameters parameters)
        {
            var spec = new ProductsandTybesandBrandsSpecification(parameters);
            var products = await _unitofwork.generciRebositorey<int, Product>().GetAllAsync(spec);
            var resalt = _mapper.Map<IEnumerable<ProductResponse>>(products);
            var count = new ProductCountSpecfications(parameters);
            return new PaginationResponse<ProductResponse>(parameters.PageIndex,parameters.PageSize,0,resalt) ;
        }

       

        public async Task<IEnumerable<BrandResponse>> GEtAllBrands()
        {
          var brands= await _unitofwork.generciRebositorey<int,ProductBrand>().GetAllAsync();
          var resalt=_mapper.Map<IEnumerable<BrandResponse>>(brands);
            return resalt;
        }

        public async Task<IEnumerable<TypeResponse>> GetALlTypes()
        {
            var types =await _unitofwork.generciRebositorey<int,ProductType>().GetAllAsync();
            var resalt = _mapper.Map<IEnumerable<TypeResponse>>(types);
            return resalt;    
        }

        public async Task<ProductResponse> Getbyid(int id)
        {
            var spec = new ProductsandTybesandBrandsSpecification(id);
           var productid =await _unitofwork.generciRebositorey<int,Product>().GetAsync(spec);
            if (productid == null) throw new ProductsNotFoundExcaption(id);
            var resalt=_mapper.Map<ProductResponse>(productid);
            return resalt;
             
        }
    }
}
