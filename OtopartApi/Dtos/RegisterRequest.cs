using System.ComponentModel.DataAnnotations;

namespace OtopartApi.Dtos
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = "Nama wajib diisi")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Nama minimal 2 karakter")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email wajib diisi")]
        [EmailAddress(ErrorMessage = "Format email tidak valid")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password wajib diisi")]
        [MinLength(6, ErrorMessage = "Password minimal 6 karakter")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Konfirmasi password wajib diisi")]
        [Compare("Password", ErrorMessage = "Konfirmasi password tidak cocok")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
