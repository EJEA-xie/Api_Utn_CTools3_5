using API_UTN_001.Models;
using Microsoft.EntityFrameworkCore;

namespace API_UTN_001.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Proveedor> Proveedores => Set<Proveedor>();
        public DbSet<Producto> Productos => Set<Producto>();
        public DbSet<Factura> Facturas => Set<Factura>();
        public DbSet<FacturaDetalle> FacturaDetalles => Set<FacturaDetalle>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración explícita para Proveedor (su PK se llama CodigoCliente)
            modelBuilder.Entity<Proveedor>()
                .HasKey(p => p.CodigoCliente);

            // Relación Factura -> Cliente (1 a Muchos)
            modelBuilder.Entity<Factura>()
                .HasOne(f => f.Cliente)
                .WithMany()
                .HasForeignKey(f => f.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación Factura -> Proveedor (1 a Muchos)
            modelBuilder.Entity<Factura>()
                .HasOne(f => f.Proveedor)
                .WithMany()
                .HasForeignKey(f => f.ProveedorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación FacturaDetalle -> Factura (1 a Muchos)
            modelBuilder.Entity<FacturaDetalle>()
                .HasOne(fd => fd.Factura)
                .WithMany() // O puedes agregar una propiedad ICollection<FacturaDetalle> en Factura si lo deseas
                .HasForeignKey(fd => fd.FacturaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación FacturaDetalle -> Producto (1 a Muchos)
            modelBuilder.Entity<FacturaDetalle>()
                .HasOne(fd => fd.Producto)
                .WithMany()
                .HasForeignKey(fd => fd.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Opcional: Ajustar precisión para tipos decimales monetarios si prefieres evitar conversiones de double a float/decimal en MariaDB
        }
    }
}
