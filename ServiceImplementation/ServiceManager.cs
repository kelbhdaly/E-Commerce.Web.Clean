using AutoMapper;
using DomainLayer.Contract;
using DomainLayer.Model.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation
{
    public class ServiceManager(IUnitOFWork _unitOFWork, IMapper _mapper, IBasketRepository _basketRepository
        , UserManager<ApplicationUser> _userManager, IConfiguration _configuration) 
    {
        private readonly Lazy<IProductService> _LazyProductService = new Lazy<IProductService>(() => new ProductService(_unitOFWork, _mapper));

        private readonly Lazy<IBasketService> _LazyBasketService = new Lazy<IBasketService>(() => new BasketService(_basketRepository, _mapper));

        private readonly Lazy<IAuthenticationService> _LazyAuthenticationService = new Lazy<IAuthenticationService>(() => new AuthenticationService(_userManager, _configuration, _mapper));
        private readonly Lazy<IOrderService> _LazyOrderService = new Lazy<IOrderService>(() => new OrderService(_mapper, _basketRepository, _unitOFWork));
        public IBasketService BasketService => _LazyBasketService.Value;
        public IProductService ProductService => _LazyProductService.Value;
        public IAuthenticationService AuthenticationService => _LazyAuthenticationService.Value;

        public IOrderService orderService => _LazyOrderService.Value;
    }
}