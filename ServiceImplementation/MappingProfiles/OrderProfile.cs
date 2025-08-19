using AutoMapper;
using DomainLayer.Model.OrderModule;
using Shared.DataTransferObject.IdentityDtos;
using Shared.DataTransferObject.OrderDTOs;

namespace ServiceImplementation.MappingProfiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<AddressDto, OrderAddress>();

            CreateMap<Order, OrderToReturnDto>()
                .ForMember(D => D.DeliveryMethod, o => o.MapFrom(src => src.DeliveryMethod.ShortName));

            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(D => D.ProductName, O => O.MapFrom(src => src.Product.ProductName))
                .ForMember(D => D.PictureUrl, O => O.MapFrom<OrderItemPictureUrlResolver>());
            CreateMap<DeliveryMethod, DeliveryMethodDtTo>();
        }
    }
}
