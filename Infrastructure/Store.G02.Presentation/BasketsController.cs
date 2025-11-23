using Microsoft.AspNetCore.Mvc;
using Store.G02.Services.Abstractions;
using Store.G02.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Presentation
{
    [ApiController]
    [Route("api/[Controller]")]
    public class BasketsController(IServiceManager _smanager) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetBasketById(string id)
        {
            var res = await _smanager.BasketService.GetBasketAsync(id);
            return Ok(res);
        }
        [HttpPost]
        public async Task<IActionResult> CreateorUpdateBasket(BasketDto dto)
        {
            var res = await _smanager.BasketService.UpdateBasketAsync(dto, TimeSpan.FromDays(1));
            return Ok(res);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteBasketById(string id)
        {
            var res = await _smanager.BasketService.DeleteBasketAsync(id);
            return NoContent();
        }
    }
}
