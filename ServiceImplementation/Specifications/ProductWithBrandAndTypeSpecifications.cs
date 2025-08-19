using DomainLayer.Model.ProductModules;
using Shared.Enums;
using Shared.QueryParameters;

namespace ServiceImplementation.Specifications
{
    internal class ProductWithBrandAndTypeSpecifications : BaseSpecifications<Product, int>
    {
        //Get All Product With Type And Brand 
        public ProductWithBrandAndTypeSpecifications(ProductQueryParameters productQuery) : base(p => (!productQuery.brandId.HasValue || p.BrandId == productQuery.brandId) &&
        (!productQuery.typeId.HasValue || p.TypeId == productQuery.typeId)
        && (string.IsNullOrWhiteSpace(productQuery.Search) || p.Name.ToLower().Contains(productQuery.Search.ToLower())))
        {
            AddInclude(P => P.ProductBrand);
            AddInclude(P => P.ProductType);

            switch (productQuery.Sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NameDes:
                    AddOrderByDescending(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDes:
                    AddOrderByDescending(p => p.Price);
                    break;
                default:

                    break;
            }
            ApplyPagination(productQuery.pageNumber, productQuery.PageSize);
        }
        public ProductWithBrandAndTypeSpecifications(int id) : base(P => P.Id == id)
        {
            AddInclude(P => P.ProductBrand);
            AddInclude(P => P.ProductType);
        }
    }
}
