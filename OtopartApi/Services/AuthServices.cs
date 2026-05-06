using Microsoft.AspNetCore.Identity.Data;
using Microsoft.IdentityModel.Tokens;
using OtopartApi.Data;
using OtopartApi.Dtos;
using OtopartApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class AuthServices
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public AuthServices(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    // ─── REGISTER ────────────────────────────────────────────────────────────

    public (bool Success, string Message) Register(OtopartApi.Dtos.RegisterRequest request)
    {
        // Cek apakah email sudah terdaftar
        bool emailExists = _context.Users.Any(u => u.Email == request.Email);
        if (emailExists)
            return (false, "Email sudah terdaftar");

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim().ToLower(),
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = "user",
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        return (true, "Pendaftaran berhasil");
    }

    // ─── LOGIN ────────────────────────────────────────────────────────────────

    public string? Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return null;

        var user = _context.Users
            .FirstOrDefault(u => u.Email == email.Trim().ToLower());

        if (user == null)
            return null;

        bool isPasswordValid;

        if (user.Password.StartsWith("$2"))
        {
            // Password sudah di-hash dengan BCrypt
            isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.Password);
        }
        else
        {
            // Password lama masih plain text — verifikasi lalu upgrade otomatis
            isPasswordValid = user.Password == password;
            if (isPasswordValid)
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(password);
                _context.SaveChanges();
            }
        }

        if (!isPasswordValid)
            return null;

        return GenerateToken(user);
    }

    // ─── HELPER ───────────────────────────────────────────────────────────────

    private string GenerateToken(User user)
    {
        var jwtKey = _config["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key tidak dikonfigurasi di appsettings");

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email,          user.Email),
            new Claim(ClaimTypes.Name,           user.Name),
            new Claim(ClaimTypes.Role,           user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}