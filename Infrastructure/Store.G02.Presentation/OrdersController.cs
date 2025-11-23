using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.G02.Services.Abstractions;
using Store.G02.Shared.Dtos.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Presentation
{
    [ApiController]
    [Route("api/[Controller]")]
    public class OrdersController(IServiceManager _smanager) : ControllerBase
    {
        [HttpPost] 
        [Authorize]
        public async Task<IActionResult> CreateOrder(OrderRequest request)
        {
            var useremailclaim = User.FindFirst(ClaimTypes.Email);
            var result = await _smanager.OrderService.CreateOrderAsync(request, useremailclaim.Value);
            return Ok(result); 
        }
    }
}
