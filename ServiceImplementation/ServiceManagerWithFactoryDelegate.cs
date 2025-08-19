using ServiceAbstraction;

namespace ServiceImplementation
{
    public class ServiceManagerWithFactoryDelegate(Func<IProductService> ProductFactory
        , Func<IBasketService> BasketFactory , 
        Func<IAuthenticationService> AuthFactory , Func<IOrderService> OrderFactory,
        Func<IPaymentService> PaymentFactory) : IServiceManager
    {
        public IProductService ProductService => ProductFactory.Invoke();

        public IBasketService BasketService => BasketFactory.Invoke();

        public IAuthenticationService AuthenticationService => AuthFactory.Invoke();

        public IOrderService orderService => OrderFactory.Invoke();

        public IPaymentService PaymentService => PaymentFactory.Invoke();
    }
}
