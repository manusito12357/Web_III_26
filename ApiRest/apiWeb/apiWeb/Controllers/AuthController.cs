using apiWeb.Data;
using apiWeb.Modelos;
using apiWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static apiWeb.DTOs.AuthDtos;

namespace apiWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;

        public AuthController(AppDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            if (await _context.Usuarios.AnyAsync(u => u.Email == email))
                return BadRequest(new { mensaje = "El correo ya está registrado." });

            var usuario = new Usuario
            {
                Nombre = dto.Nombre.Trim(),
                Email = email,
                PasswordHash = PasswordHelper.Hash(dto.Password),
                Rol = "Usuario"
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            var token = _tokenService.GenerarToken(usuario);
            return Ok(new AuthResponseDto(token, usuario.Nombre, usuario.Email, usuario.Rol));
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

            if (usuario is null || !PasswordHelper.Verify(dto.Password, usuario.PasswordHash))
                return Unauthorized(new { mensaje = "Credenciales inválidas." });

            var token = _tokenService.GenerarToken(usuario);
            return Ok(new AuthResponseDto(token, usuario.Nombre, usuario.Email, usuario.Rol));
        }
    }
}