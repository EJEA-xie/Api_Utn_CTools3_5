namespace API_UTN_001.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public String Nombre { get; set; }
        public String Descripcion { get; set; }
        public String UnidadMedida { get; set; }
        public double Precio { get; set; }
        public double IVA { get; set; }
        public int Stock { get; set; }
        public String? Categoria { get; set; }
    }
}
