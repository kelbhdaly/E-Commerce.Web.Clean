using AutoMapper;
using DomainLayer.Contract;
using DomainLayer.Exceptions;
using DomainLayer.Model.ProductModules;
using ServiceAbstraction;
using ServiceImplementation.Specifications;
using Shared;
using Shared.DataTransferObject.ProdctModuleDto;
using Shared.DataTransferObject.ProductModuleDto;
using Shared.QueryParameters;

namespace ServiceImplementation
{

    public class ProductService(IUnitOFWork _unitOFWork , IMapper _mapper) : IProductService
    {
        public async Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
        {
            var Repository = _unitOFWork.GetRepository<ProductBrand, int>();
            var Brands = await Repository.GetAllAsync();
            var BrandDto = _mapper.Map<IEnumerable<ProductBrand> , IEnumerable< BrandDto>>(Brands);
            return BrandDto;
        }

        public async Task<PaginatedResult<ProductDto>> GetAllProductsAsync(ProductQueryParameters productQuery)
        {
            ProductWithBrandAndTypeSpecifications ProductsSpecifications = new ProductWithBrandAndTypeSpecifications(productQuery);
            var Repository =  _unitOFWork.GetRepository<Product, int>();
            var Products = await Repository.GetAllAsync(ProductsSpecifications);
            var Data = _mapper.Map<IEnumerable<Product> , IEnumerable<ProductDto>>(Products);
            var productCount = Products.Count();
            var countSpec = new ProductCountSpecification(productQuery);
            var TotalCount = await Repository.countAsync(countSpec);
            return new PaginatedResult<ProductDto>(productQuery.pageNumber , productCount , TotalCount, Data);
        }

        public async Task<IEnumerable<TypeDto>> GetAllTypesAsync()
        {
            var Types =  await _unitOFWork.GetRepository<ProductType, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<ProductType> , IEnumerable<TypeDto>>(Types);
        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var Specification =new ProductWithBrandAndTypeSpecifications(id);
            var Product = await _unitOFWork.GetRepository<Product, int>().GetByIdAsync(Specification);

            if (Product is null)
            {
                throw new ProductNotFoundException(id);
            }
            return _mapper.Map<Product , ProductDto>(Product);
        }
    }
}
