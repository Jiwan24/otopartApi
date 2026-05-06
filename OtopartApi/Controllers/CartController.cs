using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OtopartApi.Dtos;
using OtopartApi.Services;

namespace OtopartApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly CartServices _service;

        public CartController(CartServices service)
        {
            _service = service;
        }

        [HttpGet("{cartId}")]
        public async Task<IActionResult> GetCart(int cartId)
        {
            return Ok(await _service.GetCart(cartId));
        }

        [HttpPost("{cartId}/add")]
        public async Task<IActionResult> Add(int cartId, AddCartDto dto)
        {
            await _service.AddToCart(cartId, dto);
            return Ok();
        }

        [HttpDelete("{cartId}/remove/{productId}")]
        public async Task<IActionResult> Remove(int cartId, int productId)
        {
            var result = await _service.RemoveItem(cartId, productId);
            if (!result) return NotFound();

            return Ok();
        }

        [HttpDelete("{cartId}/clear")]
        public async Task<IActionResult> Clear(int cartId)
        {
            await _service.ClearCart(cartId);
            return Ok();
        }
    }
}
