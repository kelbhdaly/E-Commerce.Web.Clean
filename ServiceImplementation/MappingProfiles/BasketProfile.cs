using AutoMapper;
using DomainLayer.Model.BasketModule;
using Shared.DataTransferObject.BasketModuleDto;

namespace ServiceImplementation.MappingProfiles
{
    public class BasketProfile : Profile
    {
        public BasketProfile()
        {
            CreateMap<CustomerBasket , BasketDto>().ReverseMap();
            CreateMap<BasketItem , BasketItemDto>().ReverseMap();

        }
    }
}
