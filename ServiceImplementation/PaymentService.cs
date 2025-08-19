using AutoMapper;
using DomainLayer.Contract;
using DomainLayer.Exceptions;
using DomainLayer.Model.BasketModule;
using DomainLayer.Model.OrderModule;
using Microsoft.Extensions.Configuration;
using ServiceAbstraction;
using Shared.DataTransferObject.BasketModuleDto;
using Stripe;
using Product = DomainLayer.Model.ProductModules.Product;
namespace ServiceImplementation
{
    public class PaymentService(IConfiguration _configuration,
        IBasketRepository _basketRepository, IUnitOFWork _unitOFWork 
        ,IMapper _mapper) : IPaymentService
    {
        public async Task<BasketDto> CreateOrUpdatePaymentIntent(string basketId)
        {
            //Configuration Stripe
            StripeConfiguration.ApiKey = _configuration["StripeSettings:SecretKey"];
            //Get Basket By Id
            var basket = await _basketRepository.GetBasketAsync(basketId)
                                         ?? throw new BasketNotFoundException(basketId);
            //Get Amount Product  + Delivery Method
            var productRepo = _unitOFWork.GetRepository<Product, int>();

            foreach (var item in basket.BasketItems)
            {
                var product = await productRepo.GetByIdAsync(item.Id) ?? throw new ProductNotFoundException(item.Id);
                item.Price = product.Price;
            }
            ArgumentNullException.ThrowIfNull(basket.DeliveryMethodId);
            var deliveryMethod = await _unitOFWork.GetRepository<DeliveryMethod, int>()
                .GetByIdAsync(basket.DeliveryMethodId.Value) ?? throw new DeliveryMethodNotFoundException(basket.DeliveryMethodId.Value);
            basket.ShippingPrice = deliveryMethod.Price;
            var basketAmount = (long)(basket.BasketItems.Sum(item => item.Quantity * item.Price) + deliveryMethod.Price) * 100;

            //Create PaymentIntent[Create - Update]
            var paymentIntentService = new PaymentIntentService();
            if (basket.PaymentIntentId is null) //Create
            {
                var options = new PaymentIntentCreateOptions()
                {
                    Amount = basketAmount,
                    Currency = "usd",
                    PaymentMethodTypes = ["card"],
                };
                var paymentIntent = await paymentIntentService.CreateAsync(options);
                basket.PaymentIntentId = paymentIntent.Id;
                basket.ClientSecret = paymentIntent.ClientSecret;
            }
            else //Update
            {
                var options = new PaymentIntentUpdateOptions()
                {
                    Amount = basketAmount,
                };
                await paymentIntentService.UpdateAsync(basketId, options);


            }

            //Update Basket 
            await _basketRepository.CreateOrUpdateBasketAsync(basket);
            //Return BasketDto
            return _mapper.Map<BasketDto>(basket);

        }
    }
}
