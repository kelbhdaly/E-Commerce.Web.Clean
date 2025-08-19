using DomainLayer.Model.OrderModule;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation.Specifications.OrderModuleSpecification
{
     class OrderWithPaymentIntentSpecifications : BaseSpecifications<Order , Guid>
    {
        public OrderWithPaymentIntentSpecifications(string paymentIntentId) : base(o => o.PaymentIntentId == paymentIntentId)
        {
            
        }
    }
}
