using Shared;
using Shared.DataTransferObject.ProdctModuleDto;
using Shared.DataTransferObject.ProductModuleDto;
using Shared.Enums;
using Shared.QueryParameters;

namespace ServiceAbstraction
{
    public interface IProductService
    {

        //Get all products
        Task<PaginatedResult<ProductDto>> GetAllProductsAsync(ProductQueryParameters productQuery);
        //Get product by id
        Task<ProductDto> GetProductByIdAsync(int Id);
        //Get All Brands
        Task<IEnumerable<BrandDto>> GetAllBrandsAsync();
        //Get All Types
        Task<IEnumerable<TypeDto>> GetAllTypesAsync();


    }
}
