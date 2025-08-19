using AutoMapper;
using DomainLayer.Contract;
using DomainLayer.Exceptions;
using DomainLayer.Model.OrderModule;
using DomainLayer.Model.ProductModules;
using ServiceAbstraction;
using ServiceImplementation.Specifications.OrderModuleSpecification;
using Shared.DataTransferObject.IdentityDtos;
using Shared.DataTransferObject.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation
{
    public class OrderService(IMapper _mapper, IBasketRepository _basketRepository, IUnitOFWork _unitOFWork) : IOrderService
    {
        public async Task<IEnumerable<DeliveryMethodDtTo>> GetDeliveryMethodDtAsync()
        {
            var deliveryMethod = await _unitOFWork.GetRepository<DeliveryMethod, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<DeliveryMethod>, IEnumerable<DeliveryMethodDtTo>>(deliveryMethod);
        }

        public async Task<OrderToReturnDto> GetOrderByIdAsync(Guid id)
        {
            var specification = new OrderSpecifications(id);
            var order = await _unitOFWork.GetRepository<Order, Guid>().GetByIdAsync(specification);
            return _mapper.Map<Order, OrderToReturnDto>(order);

        }

        public async Task<IEnumerable<OrderToReturnDto>> GetOrdersAsync(string email)
        {
            var specification = new OrderSpecifications(email);
            var orders = await _unitOFWork.GetRepository<Order, Guid>().GetAllAsync(specification);
            return _mapper.Map<IEnumerable<Order>, IEnumerable<OrderToReturnDto>>(orders);
        }

        async Task<OrderToReturnDto> IOrderService.CreateOrderAsync(OrderDto orderDto, string email)
        {
            //Mapping AddressDto To OrderAddress
            // GetBasket 
            var basket = await _basketRepository.GetBasketAsync(orderDto.BasketId)
               ?? throw new BasketNotFoundException(orderDto.BasketId);
            ArgumentNullException.ThrowIfNullOrEmpty(basket.PaymentIntentId);
            var orderRepo = _unitOFWork.GetRepository<Order, Guid>();
            var orderSpecification = new OrderWithPaymentIntentSpecifications(basket.PaymentIntentId);
            var existingOrder = await orderRepo.GetByIdAsync(orderSpecification);
            if (existingOrder is not null) orderRepo.Delete(existingOrder);
            List<OrderItem> orderItems = [];
            var productRepo = _unitOFWork.GetRepository<Product, int>();
            foreach (var item in basket.BasketItems)
            {
                var product = await productRepo.GetByIdAsync(item.Id)
                    ?? throw new ProductNotFoundException(item.Id);
                var orderItem = new OrderItem()
                {
                    Product = new ProductItemOrdered() { ProductId = product.Id, PictureUrl = product.PictureUrl, ProductName = product.Name },
                    Price = product.Price,
                    Quantity = item.Quantity
                };
                orderItems.Add(orderItem);
            }
            //Get Delivery 
            var orderAddress = _mapper.Map<OrderAddress>(orderDto.ShipToAddress);
            var deliveryMethod = await _unitOFWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(orderDto.DeliveryMethodId)
                ?? throw new DeliveryMethodNotFoundException(orderDto.DeliveryMethodId);
            var subTotal = orderItems.Sum(I => I.Quantity * I.Price);
            var order = new Order(email, orderAddress, deliveryMethod, orderItems, subTotal, basket.PaymentIntentId);
            await orderRepo.AddAsync(order);

            await _unitOFWork.SaveChangesAsync();
            return _mapper.Map<Order, OrderToReturnDto>(order);
        }
    }
}
