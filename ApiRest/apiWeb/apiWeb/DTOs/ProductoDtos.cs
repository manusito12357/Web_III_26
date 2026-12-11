using System.ComponentModel.DataAnnotations;

namespace apiWeb.DTOs
{
    public class ProductoDtos
    {
        public record ProductoCreateUpdateDto(
       [Required, MaxLength(120)] string Nombre,
       [MaxLength(400)] string Descripcion,
       [Range(0.01, 9999999)] decimal Precio,
       [Range(0, int.MaxValue)] int Stock,
       bool Activo = true
   );
    }
}
