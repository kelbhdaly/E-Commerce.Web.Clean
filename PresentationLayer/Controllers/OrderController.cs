using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DataTransferObject.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresentationLayer.Controllers
{
    [Authorize]
    public class OrderController(IServiceManager _serviceManager) : ApiBaseController
    {
        // Create
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto orderDto)
        {
            var CreateOrder = await _serviceManager.orderService.CreateOrderAsync(orderDto, GetEmailFromToken());
            return Ok(CreateOrder);
        }

        // Get Delivery Methods
        [AllowAnonymous]
        [HttpGet("deliveryMethods")]
        public async Task<ActionResult<IEnumerable<DeliveryMethodDtTo>>> GetDeliveryMethods()
        {
            var deliveryMethods = await _serviceManager.orderService.GetDeliveryMethodDtAsync();
            return Ok(deliveryMethods);
        }
        // Get All Order By Email
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderToReturnDto>>> GetAllOrders()
        {
            var orders = await _serviceManager.orderService.GetOrdersAsync(GetEmailFromToken());
            return Ok(orders);

        }

        // Get Order By Id
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderToReturnDto>> GetOrdersById(Guid id)
        {
            var order = await _serviceManager.orderService.GetOrderByIdAsync(id);

            return Ok(order);
        }
    }
}
