using apiWeb.Data;
using apiWeb.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using static apiWeb.DTOs.OrdenDtos;

namespace apiWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdenesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdenesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrdenResponseDto>>> GetAll()
        {
            var ordenes = await _context.Ordenes
                .Include(o => o.Usuario)
                .Include(o => o.Detalles)
                    .ThenInclude(d => d.Producto)
                .OrderByDescending(o => o.Fecha)
                .Select(o => new OrdenResponseDto(
                    o.Id,
                    o.Fecha,
                    o.Usuario != null ? o.Usuario.Nombre : "Desconocido",
                    o.Total,
                    o.Detalles.Select(d => new OrdenDetalleResponseDto(
                        d.ProductoId,
                        d.Producto != null ? d.Producto.Nombre : "Producto",
                        d.Cantidad,
                        d.PrecioUnitario,
                        d.Subtotal
                    )).ToList()
                ))
                .ToListAsync();

            return Ok(ordenes);
        }

        [HttpPost]
        public async Task<ActionResult<OrdenResponseDto>> Create([FromBody] CrearOrdenDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out int usuarioId))
                return Unauthorized();

            var itemsAgrupados = dto.Items
                .GroupBy(i => i.ProductoId)
                .Select(g => new { ProductoId = g.Key, Cantidad = g.Sum(x => x.Cantidad) })
                .ToList();

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var productoIds = itemsAgrupados.Select(i => i.ProductoId).ToList();
                var productos = await _context.Productos
                    .Where(p => productoIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id);

                var orden = new Orden
                {
                    Fecha = DateTime.UtcNow,
                    UsuarioId = usuarioId
                };

                decimal total = 0m;

                foreach (var item in itemsAgrupados)
                {
                    if (!productos.TryGetValue(item.ProductoId, out var producto) || !producto.Activo)
                        return BadRequest(new { mensaje = $"El producto {item.ProductoId} no existe o está inactivo." });

                    if (producto.Stock < item.Cantidad)
                        return BadRequest(new { mensaje = $"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock}." });

                    producto.Stock -= item.Cantidad;
                    decimal subtotal = producto.Precio * item.Cantidad;
                    total += subtotal;

                    orden.Detalles.Add(new OrdenDetalle
                    {
                        ProductoId = producto.Id,
                        Cantidad = item.Cantidad,
                        PrecioUnitario = producto.Precio,
                        Subtotal = subtotal
                    });
                }

                orden.Total = total;
                _context.Ordenes.Add(orden);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                var usuario = await _context.Usuarios.FindAsync(usuarioId);
                var response = new OrdenResponseDto(
                    orden.Id,
                    orden.Fecha,
                    usuario?.Nombre ?? "Usuario",
                    orden.Total,
                    orden.Detalles.Select(d => new OrdenDetalleResponseDto(
                        d.ProductoId,
                        productos[d.ProductoId].Nombre,
                        d.Cantidad,
                        d.PrecioUnitario,
                        d.Subtotal
                    )).ToList()
                );

                return CreatedAtAction(nameof(GetAll), new { id = orden.Id }, response);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}