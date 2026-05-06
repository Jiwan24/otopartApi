using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OtopartApi.Dtos;
using OtopartApi.Services;

namespace OtopartApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderService _service;

        public OrderController(OrderService service)
        {
            _service = service;
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout(CheckoutDto dto)
        {
            var result = await _service.Checkout(dto);

            if (result == null)
                return BadRequest("Cart kosong atau tidak ditemukan");

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAll());
        }
    }
}
