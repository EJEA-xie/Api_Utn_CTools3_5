using System.ComponentModel.DataAnnotations;

namespace API_UTN_001.Models
{
    public class Proveedor
    {
        [Key]
        public int CodigoCliente { get; set; } //PK
        public String RazonSocial { get; set; }
        public String Email { get; set; }
        public String Telefono { get; set; }
        public String Direccion { get; set; }
        public String CedulaRuc { get; set; }
    }
}
