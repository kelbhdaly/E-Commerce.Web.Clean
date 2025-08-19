using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Attributes;
using ServiceAbstraction;
using Shared;
using Shared.DataTransferObject.ProdctModuleDto;
using Shared.DataTransferObject.ProductModuleDto;
using Shared.QueryParameters;
namespace PresentationLayer.Controllers
{

    public class ProductsController(IServiceManager _serviceManager) : ApiBaseController
    {
        [Authorize]
        //Get all products
        [HttpGet]
        //[Cache]
        public async Task<ActionResult<IEnumerable<PaginatedResult<ProductDto>>>> GetAllProducts([FromQuery]ProductQueryParameters productQuery)
        {
            var products = await _serviceManager.ProductService.GetAllProductsAsync(productQuery);
            return Ok(products);
        }
        //Get product by id
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            
            var product = await _serviceManager.ProductService.GetProductByIdAsync(id);
            return Ok(product);
        }
        //Get All Brands
        [HttpGet("brands")]
        public async Task<ActionResult<IEnumerable<BrandDto>>> GetBrands()
        {
            var brands = await _serviceManager.ProductService.GetAllBrandsAsync();
            return Ok(brands);
        }

        [HttpGet("types")]
        public async Task<ActionResult<IEnumerable<TypeDto>>> GetTypes()
        {
            var types = await _serviceManager.ProductService.GetAllTypesAsync();
            return Ok(types);
        }
    }
}
