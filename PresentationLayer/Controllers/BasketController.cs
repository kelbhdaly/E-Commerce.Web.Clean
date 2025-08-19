using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DataTransferObject.BasketModuleDto;

namespace PresentationLayer.Controllers
{
 
    public class BasketController(IServiceManager _serviceManager) : ApiBaseController
    {
        //Get Basket
        [HttpGet]
        public async Task<ActionResult<BasketDto>> GetBasketAsync(string key)
        {
            var basket = await _serviceManager.BasketService.GetBasketAsync(key);
            return Ok(basket);
        }
        //Create Or Update Basket
        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto basketDto)
        {
            var Basket = await _serviceManager.BasketService.CreateOrUpdateAsync(basketDto);
            return Ok(Basket);
        }
        //Delete Basket
        [HttpDelete("{Key}")]
        public async Task<ActionResult<bool>> DeleteBasket(string key)
        {
            var Result = await _serviceManager.BasketService.DeleteBasketAsync(key);
            return Ok(Result);
        }
    }
}
