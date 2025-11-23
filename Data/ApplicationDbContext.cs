using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using prueba.Models;
using prueba.Models.Inventario;
using prueba.Models.Pedidos;

namespace prueba.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // =============================
        //      TABLAS DEL ECOMMERCE
        // =============================

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Marca> Marcas { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Orden> Ordenes { get; set; }
        public DbSet<OrdenDetalle> OrdenesDetalle { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Orden> EstadoPedido { get; set; }
        public DbSet<Kardex> Kardex { get; set; }
        public DbSet<AlertasStock> AlertasStock { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =============================
            //   CONFIGURACIONES AVANZADAS
            // =============================

            // --- CATEGORÍAS RECURSIVAS (Subcategorías infinitas) ---
            modelBuilder.Entity<Categoria>()
                .HasOne(c => c.Parent)
                .WithMany(c => c.Subcategorias)
                .HasForeignKey(c => c.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- OrdenDetalle relación ---
            modelBuilder.Entity<OrdenDetalle>()
                .HasOne(od => od.Orden)
                .WithMany(o => o.Detalles)
                .HasForeignKey(od => od.OrdenId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrdenDetalle>()
                .HasOne(od => od.Producto)
                .WithMany()
                .HasForeignKey(od => od.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- Producto ---
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)
                .WithMany()
                .HasForeignKey(p => p.CategoriaId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Marca)
                .WithMany()
                .HasForeignKey(p => p.MarcaId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Proveedor)
                .WithMany()
                .HasForeignKey(p => p.ProveedorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // --- Kardex ---
            modelBuilder.Entity<Kardex>()
                .HasOne(k => k.Producto)
                .WithMany()
                .HasForeignKey(k => k.ProductoId)
                .OnDelete(DeleteBehavior.Cascade);

            // --- Pago ---
            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Orden)
                .WithMany()
                .HasForeignKey(p => p.OrdenId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductoCategoria>()
            .HasKey(pc => new { pc.ProductoId, pc.CategoriaId });

            modelBuilder.Entity<ProductoCategoria>()
                .HasOne(pc => pc.Producto)
                .WithMany(p => p.ProductoCategorias)
                .HasForeignKey(pc => pc.ProductoId);

            modelBuilder.Entity<ProductoCategoria>()
                .HasOne(pc => pc.Categoria)
                .WithMany(c => c.ProductoCategorias)
                .HasForeignKey(pc => pc.CategoriaId);

        }
    }
}
