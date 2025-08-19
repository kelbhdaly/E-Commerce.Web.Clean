using AutoMapper;
using Microsoft.Extensions.Configuration;
using DomainLayer.Model.ProductModules;
using Shared.DataTransferObject.ProdctModuleDto;
using Shared.DataTransferObject.ProductModuleDto;
namespace ServiceImplementation.MappingProfiles
{
    public class PictureUrlResolver(IConfiguration _configuration) : IValueResolver<Product, ProductDto, string>
    {
        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.PictureUrl))
                return string.Empty;
            else
            {
                var Url = $"{_configuration.GetSection("Urls")["BaseUrl"]}{source.PictureUrl}";
                return Url;
            }
        }

    }
}
