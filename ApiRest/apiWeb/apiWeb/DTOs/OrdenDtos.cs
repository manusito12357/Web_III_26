using System.ComponentModel.DataAnnotations;

namespace apiWeb.DTOs
{
    public class OrdenDtos
    {
        public record OrdenItemRequestDto(
        int ProductoId,
        [Range(1, int.MaxValue)] int Cantidad
    );

        public record CrearOrdenDto(
            [Required, MinLength(1)] List<OrdenItemRequestDto> Items
        );

        public record OrdenDetalleResponseDto(
            int ProductoId,
            string ProductoNombre,
            int Cantidad,
            decimal PrecioUnitario,
            decimal Subtotal
        );

        public record OrdenResponseDto(
            int Id,
            DateTime Fecha,
            string UsuarioNombre,
            decimal Total,
            List<OrdenDetalleResponseDto> Detalles
        );
    }
}
