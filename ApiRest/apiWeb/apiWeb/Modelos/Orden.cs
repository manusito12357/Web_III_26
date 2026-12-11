namespace apiWeb.Modelos
{
    public class Orden
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public decimal Total { get; set; }
        public List<OrdenDetalle> Detalles { get; set; } = new();
    }
}
