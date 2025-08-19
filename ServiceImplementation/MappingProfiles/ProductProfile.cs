using AutoMapper;
using DomainLayer.Model.ProductModules;
using Shared.DataTransferObject.ProdctModuleDto;
using Shared.DataTransferObject.ProductModuleDto;

namespace ServiceImplementation.MappingProfiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {

            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.productBrand, opt => opt.MapFrom(src => src.ProductBrand.Name))
                .ForMember(dest => dest.productType, opt => opt.MapFrom(src => src.ProductType.Name))
                .ForMember(dest => dest.PictureUrl, opt => opt.MapFrom<PictureUrlResolver>());
            CreateMap<ProductType, TypeDto>();
            CreateMap<ProductBrand, BrandDto>();


        }
    }
}
