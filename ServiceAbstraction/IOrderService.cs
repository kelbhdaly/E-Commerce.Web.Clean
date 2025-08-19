using Shared.DataTransferObject.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IOrderService
    {
        //Create
        Task<OrderToReturnDto> CreateOrderAsync(OrderDto orderDto , string email);

        //Get Delivery Method   
        Task<IEnumerable<DeliveryMethodDtTo>> GetDeliveryMethodDtAsync();
        //Get All Orders
        Task<IEnumerable<OrderToReturnDto>> GetOrdersAsync(string email);
        //Get Order By Id
        Task<OrderToReturnDto> GetOrderByIdAsync(Guid id);
    }
}
