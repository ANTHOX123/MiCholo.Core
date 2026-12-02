using System.Linq;
using Microsoft.EntityFrameworkCore;
using MiCholo.Entidades;

namespace MiCholo.Datos
{
    /// <summary>
    /// Contexto de Entity Framework Core. Las tablas, claves, indices y restricciones de DBMICHOLO
    /// se generan a partir de este modelo con Add-Migration / Update-Database.
    /// </summary>
    public class MiCholoContext : DbContext
    {
        public MiCholoContext(DbContextOptions<MiCholoContext> options) : base(options) { }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<Tienda> Tiendas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<SubMenu> SubMenus { get; set; }
        public DbSet<Permiso> Permisos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<ProductoTienda> ProductosTienda { get; set; }
        public DbSet<Compra> Compras { get; set; }
        public DbSet<DetalleCompra> DetallesCompra { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetallesVenta { get; set; }
        public DbSet<MovimientoInventario> Movimientos { get; set; }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // Dinero con 2 decimales; textos acotados (los largos se indican en cada entidad)
            configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
            configurationBuilder.Properties<string>().HaveMaxLength(200);
        }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Rol>(e =>
            {
                e.ToTable("ROL");
                e.HasKey(x => x.IdRol);
                e.Property(x => x.Descripcion).HasMaxLength(60).IsRequired();
                e.HasIndex(x => x.Descripcion).IsUnique();
            });

            mb.Entity<Tienda>(e =>
            {
                e.ToTable("TIENDA");
                e.HasKey(x => x.IdTienda);
                e.Property(x => x.Nombre).HasMaxLength(60).IsRequired();
                e.Property(x => x.Ruc).HasMaxLength(20);
                e.Property(x => x.Telefono).HasMaxLength(50);
            });

            mb.Entity<Menu>(e =>
            {
                e.ToTable("MENU");
                e.HasKey(x => x.IdMenu);
                e.Property(x => x.Nombre).HasMaxLength(60).IsRequired();
                e.Property(x => x.Icono).HasMaxLength(60);
            });

            mb.Entity<SubMenu>(e =>
            {
                e.ToTable("SUBMENU");
                e.HasKey(x => x.IdSubMenu);
                e.Property(x => x.Nombre).HasMaxLength(60).IsRequired();
                e.Property(x => x.Controlador).HasMaxLength(60).IsRequired();
                e.Property(x => x.Vista).HasMaxLength(50).IsRequired();
                e.Property(x => x.Icono).HasMaxLength(50);
                e.HasOne(x => x.Menu).WithMany(m => m.SubMenus).HasForeignKey(x => x.IdMenu);
            });

            mb.Entity<Usuario>(e =>
            {
                e.ToTable("USUARIO");
                e.HasKey(x => x.IdUsuario);
                e.Property(x => x.Nombres).HasMaxLength(60).IsRequired();
                e.Property(x => x.Apellidos).HasMaxLength(60).IsRequired();
                e.Property(x => x.Correo).HasMaxLength(100).IsRequired();
                e.Property(x => x.ClaveHash).HasMaxLength(200).IsRequired();
                e.HasIndex(x => x.Correo).IsUnique();
                e.HasOne(x => x.Tienda).WithMany().HasForeignKey(x => x.IdTienda);
                e.HasOne(x => x.Rol).WithMany(r => r.Usuarios).HasForeignKey(x => x.IdRol);
            });

            mb.Entity<Permiso>(e =>
            {
                e.ToTable("PERMISO");
                e.HasKey(x => x.IdPermiso);
                e.HasIndex(x => new { x.IdRol, x.IdSubMenu }).IsUnique();
                e.HasOne(x => x.Rol).WithMany(r => r.Permisos).HasForeignKey(x => x.IdRol);
                e.HasOne(x => x.SubMenu).WithMany().HasForeignKey(x => x.IdSubMenu);
            });

            mb.Entity<Categoria>(e =>
            {
                e.ToTable("CATEGORIA");
                e.HasKey(x => x.IdCategoria);
                e.Property(x => x.Descripcion).IsRequired();
                e.HasIndex(x => x.Descripcion).IsUnique();
            });

            mb.Entity<Cliente>(e =>
            {
                e.ToTable("CLIENTE");
                e.HasKey(x => x.IdCliente);
                e.Property(x => x.TipoDocumento).HasMaxLength(20).IsRequired();
                e.Property(x => x.NumeroDocumento).HasMaxLength(20).IsRequired();
                e.Property(x => x.Nombre).IsRequired();
                e.Property(x => x.Telefono).HasMaxLength(40);
                e.HasIndex(x => x.NumeroDocumento).IsUnique();
            });

            mb.Entity<Proveedor>(e =>
            {
                e.ToTable("PROVEEDOR");
                e.HasKey(x => x.IdProveedor);
                e.Property(x => x.Ruc).HasMaxLength(20).IsRequired();
                e.Property(x => x.RazonSocial).IsRequired();
                e.Property(x => x.Telefono).HasMaxLength(50);
                e.Property(x => x.Correo).HasMaxLength(100);
                e.HasIndex(x => x.Ruc).IsUnique();
            });

            mb.Entity<Producto>(e =>
            {
                e.ToTable("PRODUCTO");
                e.HasKey(x => x.IdProducto);
                e.Property(x => x.Codigo).HasMaxLength(20).IsRequired();
                e.Property(x => x.Nombre).IsRequired();
                e.HasIndex(x => x.Codigo).IsUnique();
                e.HasOne(x => x.Categoria).WithMany().HasForeignKey(x => x.IdCategoria);
            });

            mb.Entity<ProductoTienda>(e =>
            {
                e.ToTable("PRODUCTO_TIENDA", t =>
                {
                    t.HasCheckConstraint("CK_PRODUCTO_TIENDA_Stock", "[Stock] >= 0");
                    t.HasCheckConstraint("CK_PRODUCTO_TIENDA_StockMinimo", "[StockMinimo] >= 0");
                    t.HasCheckConstraint("CK_PRODUCTO_TIENDA_Precios", "[PrecioUnidadCompra] >= 0 AND [PrecioUnidadVenta] >= 0");
                });
                e.HasKey(x => x.IdProductoTienda);
                e.Property(x => x.RowVersion).IsRowVersion();
                e.HasIndex(x => new { x.IdProducto, x.IdTienda }).IsUnique();
                e.HasOne(x => x.Producto).WithMany().HasForeignKey(x => x.IdProducto);
                e.HasOne(x => x.Tienda).WithMany().HasForeignKey(x => x.IdTienda);
            });

            mb.Entity<Compra>(e =>
            {
                e.ToTable("COMPRA");
                e.HasKey(x => x.IdCompra);
                e.Property(x => x.TipoComprobante).HasMaxLength(50);
                e.HasIndex(x => x.FechaRegistro);
                e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.IdUsuario);
                e.HasOne(x => x.Proveedor).WithMany().HasForeignKey(x => x.IdProveedor);
                e.HasOne(x => x.Tienda).WithMany().HasForeignKey(x => x.IdTienda);
            });

            mb.Entity<DetalleCompra>(e =>
            {
                e.ToTable("DETALLE_COMPRA", t => t.HasCheckConstraint("CK_DETALLE_COMPRA_Cantidad", "[Cantidad] > 0"));
                e.HasKey(x => x.IdDetalleCompra);
                e.HasOne(x => x.Compra).WithMany(c => c.Detalles).HasForeignKey(x => x.IdCompra);
                e.HasOne(x => x.Producto).WithMany().HasForeignKey(x => x.IdProducto);
            });

            mb.Entity<Venta>(e =>
            {
                e.ToTable("VENTA");
                e.HasKey(x => x.IdVenta);
                e.Property(x => x.Codigo).HasMaxLength(20).IsRequired();
                e.Property(x => x.TipoDocumento).HasMaxLength(50).IsRequired();
                e.HasIndex(x => x.ValorCodigo).IsUnique();
                e.HasIndex(x => x.FechaRegistro);
                e.HasOne(x => x.Tienda).WithMany().HasForeignKey(x => x.IdTienda);
                e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.IdUsuario);
                e.HasOne(x => x.Cliente).WithMany().HasForeignKey(x => x.IdCliente);
            });

            mb.Entity<DetalleVenta>(e =>
            {
                e.ToTable("DETALLE_VENTA", t => t.HasCheckConstraint("CK_DETALLE_VENTA_Cantidad", "[Cantidad] > 0"));
                e.HasKey(x => x.IdDetalleVenta);
                e.HasOne(x => x.Venta).WithMany(v => v.Detalles).HasForeignKey(x => x.IdVenta);
                e.HasOne(x => x.Producto).WithMany().HasForeignKey(x => x.IdProducto);
            });

            mb.Entity<MovimientoInventario>(e =>
            {
                e.ToTable("MOVIMIENTO_INVENTARIO", t =>
                {
                    t.HasCheckConstraint("CK_MOVIMIENTO_Tipo", "[TipoMovimiento] IN ('ENTRADA','SALIDA','AJUSTE')");
                    t.HasCheckConstraint("CK_MOVIMIENTO_Cantidad", "[Cantidad] <> 0");
                });
                e.HasKey(x => x.IdMovimiento);
                e.Property(x => x.TipoMovimiento).HasMaxLength(20).IsRequired();
                e.Property(x => x.Motivo).HasMaxLength(50).IsRequired();
                e.Property(x => x.Referencia).HasMaxLength(60);
                e.Property(x => x.Observacion).HasMaxLength(200);
                e.HasIndex(x => new { x.IdProducto, x.IdTienda, x.FechaRegistro });
                e.HasOne(x => x.Producto).WithMany().HasForeignKey(x => x.IdProducto);
                e.HasOne(x => x.Tienda).WithMany().HasForeignKey(x => x.IdTienda);
                e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.IdUsuario);
            });

            // Sin borrado en cascada: los registros se desactivan (baja logica), nunca se pierden en cadena
            foreach (var fk in mb.Model.GetEntityTypes().SelectMany(t => t.GetForeignKeys()))
                fk.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
