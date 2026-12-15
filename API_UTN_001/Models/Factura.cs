using System.ComponentModel.DataAnnotations;

namespace API_UTN_001.Models
{
    public class Factura
    {
        [Key]
        public int Id { get; set; } //PK
        public String NumeroFactura { get; set; }
        public String Autorizacion { get; set; }
        public String ClaveAcceso { get; set; }
        public DateTime FechaEmision { get; set; }
        public double SubTotal { get; set; }
        public double IVA { get; set; }
        public double Total { get; set; }
        public int ClienteId { get; set; }
        public int ProveedorId { get; set; }
        public Cliente? Cliente { get; set; }
        public Proveedor? Proveedor { get; set; }
        public List<FacturaDetalle>? FacturaDetalle { get; set; }
    }
}
