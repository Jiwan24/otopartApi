using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using OtopartApi.Dtos;
using RegisterRequest = OtopartApi.Dtos.RegisterRequest;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthServices _authService;

    public AuthController(AuthServices authService)
    {
        _authService = authService;
    }

    // POST api/auth/register
    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest body)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (success, message) = _authService.Register(body);

        if (!success)
            return Conflict(new { message }); // 409 jika email sudah ada

        return Ok(new { message });
    }

    // POST api/auth/login
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest body)
    {
        if (body == null)
            return BadRequest(new { message = "Request body tidak boleh kosong" });

        if (string.IsNullOrWhiteSpace(body.Email) || string.IsNullOrWhiteSpace(body.Password))
            return BadRequest(new { message = "Email dan password wajib diisi" });

        var token = _authService.Login(body.Email, body.Password);

        if (token == null)
            return Unauthorized(new { message = "Email atau password salah" });

        return Ok(new { token });
    }
}