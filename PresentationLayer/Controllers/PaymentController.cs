using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers;
using ServiceAbstraction;
using Shared.DataTransferObject.BasketModuleDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    public class PaymentController(IServiceManager _serviceManager) : ApiBaseController
    {
        [HttpPost("{BasketId}")]
        public async Task<ActionResult<BasketDto>> CreateOrUpdatePaymentIntent(string BasketId)
        {
            var Basket = await _serviceManager.PaymentService.CreateOrUpdatePaymentIntent(BasketId);
            return Ok(Basket);
        }
    }
}
