using apiWeb.Data;
using apiWeb.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static apiWeb.DTOs.ProductoDtos;

namespace apiWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetAll()
        {
            var productos = await _context.Productos
                .OrderBy(p => p.Id)
                .ToListAsync();
            return Ok(productos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetById(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto is null) return NotFound(new { mensaje = "Producto no encontrado." });
            return Ok(producto);
        }

        [HttpPost]
        public async Task<ActionResult<Producto>> Create([FromBody] ProductoCreateUpdateDto dto)
        {
            var producto = new Producto
            {
                Nombre = dto.Nombre.Trim(),
                Descripcion = dto.Descripcion.Trim(),
                Precio = dto.Precio,
                Stock = dto.Stock,
                Activo = dto.Activo
            };

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = producto.Id }, producto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductoCreateUpdateDto dto)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto is null) return NotFound(new { mensaje = "Producto no encontrado." });

            producto.Nombre = dto.Nombre.Trim();
            producto.Descripcion = dto.Descripcion.Trim();
            producto.Precio = dto.Precio;
            producto.Stock = dto.Stock;
            producto.Activo = dto.Activo;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto is null) return NotFound(new { mensaje = "Producto no encontrado." });

            bool tieneOrdenes = await _context.OrdenDetalles.AnyAsync(d => d.ProductoId == id);
            if (tieneOrdenes)
            {
                producto.Activo = false;
                await _context.SaveChangesAsync();
                return NoContent();
            }

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}