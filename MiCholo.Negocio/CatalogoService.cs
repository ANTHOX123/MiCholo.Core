using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MiCholo.Datos;
using MiCholo.Entidades;

namespace MiCholo.Negocio
{
    /// <summary>RF-02 a RF-05: productos, categorias, proveedores, clientes y tiendas.</summary>
    public class CatalogoService
    {
        private readonly MiCholoContext _db;

        public CatalogoService(MiCholoContext db) { _db = db; }

        // ---------- Categorias (RF-03) ----------
        public Task<List<Categoria>> ListarCategoriasAsync() { return _db.Categorias.AsNoTracking().OrderBy(c => c.Descripcion).ToListAsync(); }
        public Task<Categoria> ObtenerCategoriaAsync(int id) { return _db.Categorias.AsNoTracking().FirstOrDefaultAsync(c => c.IdCategoria == id); }

        public async Task<Resultado> GuardarCategoriaAsync(Categoria c)
        {
            string d = (c == null ? "" : c.Descripcion ?? "").Trim();
            if (d.Length == 0) return Resultado.Error("Ingrese la descripcion de la categoria.");
            if (await _db.Categorias.AnyAsync(x => x.Descripcion == d && x.IdCategoria != c.IdCategoria))
                return Resultado.Error("La categoria ya existe.");
            Categoria e = c.IdCategoria == 0 ? new Categoria() : await _db.Categorias.FirstOrDefaultAsync(x => x.IdCategoria == c.IdCategoria);
            if (e == null) return Resultado.Error("La categoria no existe.");
            if (c.IdCategoria == 0) _db.Categorias.Add(e);
            e.Descripcion = d;
            e.Activo = c.IdCategoria == 0 ? true : c.Activo;
            await _db.SaveChangesAsync();
            return Resultado.Ok("Categoria guardada.", e.IdCategoria);
        }

        public async Task<Resultado> DesactivarCategoriaAsync(int id)
        {
            var e = await _db.Categorias.FirstOrDefaultAsync(x => x.IdCategoria == id);
            if (e == null) return Resultado.Error("La categoria no existe.");
            if (await _db.Productos.AnyAsync(p => p.IdCategoria == id && p.Activo))
                return Resultado.Error("No se puede eliminar: hay productos activos en esta categoria.");
            e.Activo = false;
            await _db.SaveChangesAsync();
            return Resultado.Ok("Categoria eliminada.");
        }

        // ---------- Clientes (RF-05) ----------
        public Task<List<Cliente>> ListarClientesAsync() { return _db.Clientes.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync(); }
        public Task<Cliente> ObtenerClienteAsync(int id) { return _db.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.IdCliente == id); }

        public async Task<Resultado> GuardarClienteAsync(Cliente c)
        {
            if (c == null) return Resultado.Error("Datos no validos.");
            string nombre = (c.Nombre ?? "").Trim();
            string doc = (c.NumeroDocumento ?? "").Trim();
            string tipo = (c.TipoDocumento ?? "").Trim().ToUpperInvariant();
            if (nombre.Length == 0) return Resultado.Error("Ingrese el nombre del cliente.");
            if (doc.Length == 0) return Resultado.Error("Ingrese el numero de documento.");
            if (tipo == "DNI" && !Regex.IsMatch(doc, @"^\d{8}$")) return Resultado.Error("El DNI debe tener 8 digitos.");
            if (tipo == "RUC" && !Regex.IsMatch(doc, @"^\d{11}$")) return Resultado.Error("El RUC debe tener 11 digitos.");
            if (tipo != "DNI" && tipo != "RUC" && tipo != "CE") return Resultado.Error("Tipo de documento no valido.");
            if (await _db.Clientes.AnyAsync(x => x.NumeroDocumento == doc && x.IdCliente != c.IdCliente))
                return Resultado.Error("El documento ya esta registrado.");

            Cliente e = c.IdCliente == 0 ? new Cliente() : await _db.Clientes.FirstOrDefaultAsync(x => x.IdCliente == c.IdCliente);
            if (e == null) return Resultado.Error("El cliente no existe.");
            if (c.IdCliente == 0) _db.Clientes.Add(e);
            e.TipoDocumento = tipo; e.NumeroDocumento = doc; e.Nombre = nombre;
            e.Direccion = (c.Direccion ?? "").Trim(); e.Telefono = (c.Telefono ?? "").Trim();
            e.Activo = c.IdCliente == 0 ? true : c.Activo;
            await _db.SaveChangesAsync();
            return Resultado.Ok("Cliente guardado.", e.IdCliente);
        }

        public async Task<Resultado> DesactivarClienteAsync(int id)
        {
            var e = await _db.Clientes.FirstOrDefaultAsync(x => x.IdCliente == id);
            if (e == null) return Resultado.Error("El cliente no existe.");
            if (e.NumeroDocumento == ClienteVarios) return Resultado.Error("El cliente generico no se puede eliminar.");
            e.Activo = false;
            await _db.SaveChangesAsync();
            return Resultado.Ok("Cliente eliminado.");
        }

        /// <summary>Documento del cliente generico para ventas sin identificar.</summary>
        public const string ClienteVarios = "00000000";

        // ---------- Proveedores (RF-04) ----------
        public Task<List<Proveedor>> ListarProveedoresAsync() { return _db.Proveedores.AsNoTracking().OrderBy(p => p.RazonSocial).ToListAsync(); }
        public Task<Proveedor> ObtenerProveedorAsync(int id) { return _db.Proveedores.AsNoTracking().FirstOrDefaultAsync(p => p.IdProveedor == id); }

        public async Task<Resultado> GuardarProveedorAsync(Proveedor p)
        {
            if (p == null) return Resultado.Error("Datos no validos.");
            string ruc = (p.Ruc ?? "").Trim();
            string razon = (p.RazonSocial ?? "").Trim();
            if (!Regex.IsMatch(ruc, @"^\d{11}$")) return Resultado.Error("El RUC debe tener 11 digitos.");
            if (razon.Length == 0) return Resultado.Error("Ingrese la razon social.");
            string correo = (p.Correo ?? "").Trim();
            if (correo.Length > 0 && !Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) return Resultado.Error("Correo no valido.");
            if (await _db.Proveedores.AnyAsync(x => x.Ruc == ruc && x.IdProveedor != p.IdProveedor))
                return Resultado.Error("El RUC ya esta registrado.");

            Proveedor e = p.IdProveedor == 0 ? new Proveedor() : await _db.Proveedores.FirstOrDefaultAsync(x => x.IdProveedor == p.IdProveedor);
            if (e == null) return Resultado.Error("El proveedor no existe.");
            if (p.IdProveedor == 0) _db.Proveedores.Add(e);
            e.Ruc = ruc; e.RazonSocial = razon; e.Correo = correo;
            e.Telefono = (p.Telefono ?? "").Trim(); e.Direccion = (p.Direccion ?? "").Trim();
            e.Activo = p.IdProveedor == 0 ? true : p.Activo;
            await _db.SaveChangesAsync();
            return Resultado.Ok("Proveedor guardado.", e.IdProveedor);
        }

        public async Task<Resultado> DesactivarProveedorAsync(int id)
        {
            var e = await _db.Proveedores.FirstOrDefaultAsync(x => x.IdProveedor == id);
            if (e == null) return Resultado.Error("El proveedor no existe.");
            e.Activo = false;
            await _db.SaveChangesAsync();
            return Resultado.Ok("Proveedor eliminado.");
        }

        // ---------- Tiendas ----------
        public Task<List<Tienda>> ListarTiendasAsync() { return _db.Tiendas.AsNoTracking().OrderBy(t => t.Nombre).ToListAsync(); }
        public Task<Tienda> ObtenerTiendaAsync(int id) { return _db.Tiendas.AsNoTracking().FirstOrDefaultAsync(t => t.IdTienda == id); }

        public async Task<Resultado> GuardarTiendaAsync(Tienda t)
        {
            if (t == null) return Resultado.Error("Datos no validos.");
            string nombre = (t.Nombre ?? "").Trim();
            string ruc = (t.Ruc ?? "").Trim();
            if (nombre.Length == 0) return Resultado.Error("Ingrese el nombre de la tienda.");
            if (ruc.Length > 0 && !Regex.IsMatch(ruc, @"^\d{11}$")) return Resultado.Error("El RUC debe tener 11 digitos.");
            Tienda e = t.IdTienda == 0 ? new Tienda() : await _db.Tiendas.FirstOrDefaultAsync(x => x.IdTienda == t.IdTienda);
            if (e == null) return Resultado.Error("La tienda no existe.");
            if (t.IdTienda == 0) _db.Tiendas.Add(e);
            e.Nombre = nombre; e.Ruc = ruc;
            e.Direccion = (t.Direccion ?? "").Trim(); e.Telefono = (t.Telefono ?? "").Trim();
            e.Activo = t.IdTienda == 0 ? true : t.Activo;
            await _db.SaveChangesAsync();
            return Resultado.Ok("Tienda guardada.", e.IdTienda);
        }

        public async Task<Resultado> DesactivarTiendaAsync(int id)
        {
            var e = await _db.Tiendas.FirstOrDefaultAsync(x => x.IdTienda == id);
            if (e == null) return Resultado.Error("La tienda no existe.");
            if (await _db.Usuarios.AnyAsync(u => u.IdTienda == id && u.Activo))
                return Resultado.Error("No se puede eliminar: hay usuarios activos asignados a esta tienda.");
            e.Activo = false;
            await _db.SaveChangesAsync();
            return Resultado.Ok("Tienda eliminada.");
        }

        // ---------- Productos (RF-02) ----------
        public Task<List<Producto>> ListarProductosAsync()
        {
            return _db.Productos.AsNoTracking().Include(p => p.Categoria).OrderBy(p => p.Codigo).ToListAsync();
        }

        public Task<Producto> ObtenerProductoAsync(int id) { return _db.Productos.AsNoTracking().FirstOrDefaultAsync(p => p.IdProducto == id); }

        public async Task<Resultado> GuardarProductoAsync(Producto p)
        {
            if (p == null) return Resultado.Error("Datos no validos.");
            string nombre = (p.Nombre ?? "").Trim();
            if (nombre.Length == 0) return Resultado.Error("Ingrese el nombre del producto.");
            if (p.IdCategoria <= 0) return Resultado.Error("Seleccione la categoria.");
            if (!await _db.Categorias.AnyAsync(c => c.IdCategoria == p.IdCategoria && c.Activo))
                return Resultado.Error("La categoria no existe o esta inactiva.");
            if (await _db.Productos.AnyAsync(x => x.Nombre == nombre && x.Descripcion == (p.Descripcion ?? "").Trim() && x.IdProducto != p.IdProducto))
                return Resultado.Error("Ya existe un producto con ese nombre y descripcion.");

            Producto e;
            if (p.IdProducto == 0)
            {
                e = new Producto();
                // codigo correlativo generado por el sistema: no puede duplicarse (CP-05)
                int siguiente = (await _db.Productos.Select(x => (int?)x.ValorCodigo).MaxAsync() ?? 0) + 1;
                e.ValorCodigo = siguiente;
                e.Codigo = siguiente.ToString("D6");
                _db.Productos.Add(e);
            }
            else
            {
                e = await _db.Productos.FirstOrDefaultAsync(x => x.IdProducto == p.IdProducto);
                if (e == null) return Resultado.Error("El producto no existe.");
            }
            e.Nombre = nombre; e.Descripcion = (p.Descripcion ?? "").Trim(); e.IdCategoria = p.IdCategoria;
            e.Activo = p.IdProducto == 0 ? true : p.Activo;
            await _db.SaveChangesAsync();
            return Resultado.Ok("Producto guardado.", e.IdProducto);
        }

        public async Task<Resultado> DesactivarProductoAsync(int id)
        {
            var e = await _db.Productos.FirstOrDefaultAsync(x => x.IdProducto == id);
            if (e == null) return Resultado.Error("El producto no existe.");
            if (await _db.ProductosTienda.AnyAsync(x => x.IdProducto == id && x.Stock > 0 && x.Activo))
                return Resultado.Error("No se puede eliminar: el producto tiene stock en alguna tienda.");
            e.Activo = false;
            await _db.SaveChangesAsync();
            return Resultado.Ok("Producto eliminado.");
        }
    }
}
