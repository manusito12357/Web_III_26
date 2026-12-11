using System.ComponentModel.DataAnnotations;

namespace apiWeb.DTOs
{
    public class AuthDtos
    {
        public record RegisterDto(
        [Required] string Nombre,
        [Required, EmailAddress] string Email,
        [Required, MinLength(6)] string Password
    );

        public record LoginDto(
            [Required, EmailAddress] string Email,
            [Required] string Password
        );

        public record AuthResponseDto(
            string Token,
            string Nombre,
            string Email,
            string Rol
        );
    }
}
