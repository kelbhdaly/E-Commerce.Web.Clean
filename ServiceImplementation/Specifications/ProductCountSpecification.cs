using DomainLayer.Model.ProductModules;
using Shared.QueryParameters;

namespace ServiceImplementation.Specifications
{
    internal class ProductCountSpecification : BaseSpecifications<Product, int>
    {       
        public ProductCountSpecification(ProductQueryParameters productQuery) : base(p => (!productQuery.brandId.HasValue || p.BrandId == productQuery.brandId) &&
        (!productQuery.typeId.HasValue || p.TypeId == productQuery.typeId)
        && (string.IsNullOrWhiteSpace(productQuery.Search) || p.Name.ToLower().Contains(productQuery.Search.ToLower())))
        {
        }

    }
}
