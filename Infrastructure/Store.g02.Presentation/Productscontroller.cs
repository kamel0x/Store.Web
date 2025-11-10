using Microsoft.AspNetCore.Mvc;
using Store.g02.Services.Abstractions.Products;
using Store.g02.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Presentation
{
    internal class Productscontrolle
    {
        [ApiController]
        [Route("api/[controller]")]
        public class ProductsController(IproductServies _serviceManager) : ControllerBase
        {
            [HttpGet]
            public async Task<IActionResult> GetAllProducts([FromQuery] ProductQueryParameters parameters)
            {
                
                var resalt = await _serviceManager.Getall( parameters );
                if (resalt == null)
                {
                    return NotFound();
                }
                return Ok(resalt);
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> GetProductById(int? id)
            {
               
                var resalt = await _serviceManager.Getbyid(id.Value);

                return Ok(resalt);
            }


            [HttpGet("{brands}")]


            public async Task <IActionResult> GetAllBrands()
            {
                var barnds= await _serviceManager.GEtAllBrands();
                if (barnds == null)
                {
                    return BadRequest();
                }
                return Ok(barnds);
            }

            [HttpGet ("{tybes}")]
            public async Task<IActionResult> GetAllTybes()
            {
                var tybes = _serviceManager.GetALlTypes();
                if (tybes == null)
                {
                    return BadRequest();
                }
                return Ok(tybes);
            }
        }
    }

}