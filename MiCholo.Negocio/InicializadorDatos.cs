using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MiCholo.Datos;
using MiCholo.Entidades;

namespace MiCholo.Negocio
{
    /// <summary>
    /// Datos iniciales: roles, menu, permisos, usuarios de prueba y un catalogo pequeno.
    /// Solo corre si la base esta vacia (no recrea ni modifica el esquema: eso lo hacen las migraciones).
    /// </summary>
    public static class InicializadorDatos
    {
        public const string ClaveAdmin = "Admin#2026";
        public const string ClaveVendedor = "Vendedor#2026";

        public static async Task EjecutarAsync(MiCholoContext db)
        {
            if (await db.Roles.AnyAsync()) return;

            var admin = new Rol { Descripcion = "ADMINISTRADOR" };
            var vendedor = new Rol { Descripcion = "VENDEDOR" };
            db.Roles.AddRange(admin, vendedor);

            var tienda = new Tienda { Nombre = "Tiendas Mi Cholo - Sede Central", Ruc = "20000000001", Direccion = "Cajamarca, Peru", Telefono = "000000000" };
            db.Tiendas.Add(tienda);

            // Menu: (menu, icono, [(opcion, controlador, vista, icono)])
            var definicion = new List<(string, string, (string, string, string, string)[])>
            {
                 ("Administraci\u00f3n", "fas fa-tools", new[] {  //modificación de nombre, para mayor claridad en el menu
                    ("Roles", "Rol", "Crear", "fas fa-user-tag"), ("Asignar Permisos", "Permisos", "Crear", "fas fa-user-lock"),
                    ("Usuarios", "Usuario", "Crear", "fas fa-users-cog"), ("Categorias", "Categoria", "Crear", "fab fa-wpforms"),
                    ("Productos", "Producto", "Crear", "fas fa-box-open"), ("Tiendas", "Tienda", "Crear", "fas fa-store-alt") }),
                ("Clientes", "fas fa-user-friends", new[] { ("Clientes", "Cliente", "Crear", "fas fa-user-shield") }),
                ("Compras", "fas fa-cart-arrow-down", new[] {
                    ("Proveedores", "Proveedor", "Crear", "fas fa-shipping-fast"), ("Asignar producto a Tienda", "Producto", "Asignar", "fas fa-dolly"),
                    ("Registrar Compra (entrada)", "Compra", "Crear", "fas fa-cart-arrow-down"), ("Consultar Compra", "Compra", "Consultar", "far fa-list-alt") }),
                ("Ventas", "fas fa-cash-register", new[] {
                    ("Registrar Venta", "Venta", "Crear", "fas fa-cash-register"), ("Consultar Venta", "Venta", "Consultar", "far fa-clipboard") }),
                ("Inventario", "fas fa-warehouse", new[] {
                    ("Consultar Stock", "Stock", "Consultar", "fas fa-boxes"), ("Alertas de Stock Minimo", "Stock", "Alertas", "fas fa-exclamation-triangle"),
                    ("Ajustes de Inventario", "Ajuste", "Crear", "fas fa-sliders-h"), ("Movimientos (Kardex)", "Movimiento", "Consultar", "fas fa-exchange-alt") }),
                ("Reportes", "far fa-clipboard", new[] {
                    ("Existencias por tienda", "Reporte", "Existencias", "fas fa-boxes"), ("Ventas", "Reporte", "Ventas", "fas fa-shopping-basket"),
                    ("Rentabilidad", "Reporte", "Rentabilidad", "fas fa-chart-line") })
            };
            var subMenus = new List<SubMenu>();
            foreach (var (nombre, icono, opciones) in definicion)
            {
                var menu = new Menu { Nombre = nombre, Icono = icono };
                db.Menus.Add(menu);
                foreach (var (n, c, v, i) in opciones)
                {
                    var sub = new SubMenu { Menu = menu, Nombre = n, Controlador = c, Vista = v, Icono = i };
                    subMenus.Add(sub);
                    db.SubMenus.Add(sub);
                }
            }

            // El administrador usa todo; el vendedor solo ventas, clientes y stock (HU-02, HU-03, HU-05)
            var paraVendedor = new[] { "Venta", "Cliente", "Stock" };
            foreach (var s in subMenus)
            {
                db.Permisos.Add(new Permiso { Rol = admin, SubMenu = s, Activo = true });
                db.Permisos.Add(new Permiso { Rol = vendedor, SubMenu = s, Activo = paraVendedor.Contains(s.Controlador) });
            }

            var usuarioAdmin = new Usuario { Nombres = "Administrador", Apellidos = "Mi Cholo", Correo = "admin@micholo.com", ClaveHash = Seguridad.HashClave(ClaveAdmin), Tienda = tienda, Rol = admin };
            db.Usuarios.AddRange(usuarioAdmin,
                new Usuario { Nombres = "Vendedor", Apellidos = "Mi Cholo", Correo = "vendedor@micholo.com", ClaveHash = Seguridad.HashClave(ClaveVendedor), Tienda = tienda, Rol = vendedor });

            var categorias = new[] { "Abarrotes", "Bebidas", "Lacteos", "Limpieza", "Snacks" }.ToDictionary(n => n, n => new Categoria { Descripcion = n });
            db.Categorias.AddRange(categorias.Values);

            db.Clientes.AddRange(
                new Cliente { TipoDocumento = "DNI", NumeroDocumento = CatalogoService.ClienteVarios, Nombre = "CLIENTE VARIOS", Direccion = "-", Telefono = "-" },
                new Cliente { TipoDocumento = "DNI", NumeroDocumento = "12345678", Nombre = "Cliente de prueba", Direccion = "Cajamarca", Telefono = "999999999" });
            db.Proveedores.AddRange(
                new Proveedor { Ruc = "20000000002", RazonSocial = "DISTRIBUIDORA DE PRUEBA 01", Telefono = "000000001", Correo = "proveedor1@ejemplo.com", Direccion = "Cajamarca" },
                new Proveedor { Ruc = "20000000003", RazonSocial = "DISTRIBUIDORA DE PRUEBA 02", Telefono = "000000002", Correo = "proveedor2@ejemplo.com", Direccion = "Cajamarca" });

            // Catalogo de prueba: (nombre, descripcion, categoria, costo, venta, stock, minimo)
            var catalogo = new (string, string, string, decimal, decimal, int, int)[]
            {
                ("Arroz extra", "Bolsa 1 kg", "Abarrotes", 3.80m, 4.80m, 60, 10),
                ("Azucar rubia", "Bolsa 1 kg", "Abarrotes", 3.20m, 4.20m, 40, 10),
                ("Aceite vegetal", "Botella 1 L", "Abarrotes", 7.50m, 9.50m, 25, 8),
                ("Leche evaporada", "Lata 400 g", "Lacteos", 3.10m, 3.90m, 36, 12),
                ("Gaseosa", "Botella 1.5 L", "Bebidas", 5.50m, 7.50m, 8, 10),      // bajo el minimo: genera alerta
                ("Agua sin gas", "Botella 625 ml", "Bebidas", 0.90m, 1.50m, 10, 10), // igual al minimo: genera alerta
                ("Detergente en polvo", "Bolsa 800 g", "Limpieza", 9.00m, 12.50m, 18, 5),
                ("Galletas de soda", "Paquete x6", "Snacks", 1.10m, 1.80m, 50, 10)
            };
            int orden = 0;
            foreach (var (nombre, descripcion, cat, costo, venta, stock, minimo) in catalogo)
            {
                orden++;
                var producto = new Producto { ValorCodigo = orden, Codigo = orden.ToString("D6"), Nombre = nombre, Descripcion = descripcion, Categoria = categorias[cat] };
                db.Productos.Add(producto);
                db.ProductosTienda.Add(new ProductoTienda { Producto = producto, Tienda = tienda, PrecioUnidadCompra = costo, PrecioUnidadVenta = venta, Stock = stock, StockMinimo = minimo, Iniciado = true });
                db.Movimientos.Add(new MovimientoInventario
                {
                    Producto = producto, Tienda = tienda, Usuario = usuarioAdmin, TipoMovimiento = TipoMovimiento.Entrada, Cantidad = stock,
                    StockResultante = stock, Motivo = "INVENTARIO INICIAL", Referencia = "CARGA INICIAL", Observacion = "Datos de prueba"
                });
            }

            await db.SaveChangesAsync();
        }
    }
}
