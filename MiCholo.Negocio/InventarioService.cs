using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MiCholo.Datos;
using MiCholo.Entidades;

namespace MiCholo.Negocio
{
    /// <summary>RF-09 a RF-13: asignacion de productos a tiendas, stock en tiempo real, alertas, ajustes y kardex.</summary>
    public class InventarioService
    {
        public static readonly string[] TiposAjuste = { "MERMA", "DEVOLUCION", "CORRECCION" };

        private readonly MiCholoContext _db;

        public InventarioService(MiCholoContext db) { _db = db; }

        /// <summary>RF-13. idTienda = 0 para todas las tiendas.</summary>
        public async Task<List<StockFila>> ConsultarStockAsync(int idTienda, bool soloAlertas, string buscar)
        {
            var q = _db.ProductosTienda.AsNoTracking().Where(x => x.Activo && x.Producto.Activo);
            if (idTienda > 0) q = q.Where(x => x.IdTienda == idTienda);
            if (soloAlertas) q = q.Where(x => x.Iniciado && x.Stock <= x.StockMinimo);
            buscar = (buscar ?? "").Trim();
            if (buscar.Length > 0) q = q.Where(x => x.Producto.Nombre.Contains(buscar) || x.Producto.Codigo.Contains(buscar));

            return await q.OrderBy(x => x.Tienda.Nombre).ThenBy(x => x.Producto.Nombre)
                .Select(x => new StockFila
                {
                    IdProductoTienda = x.IdProductoTienda, IdProducto = x.IdProducto, IdTienda = x.IdTienda,
                    Tienda = x.Tienda.Nombre, Codigo = x.Producto.Codigo, Producto = x.Producto.Nombre,
                    Descripcion = x.Producto.Descripcion, Categoria = x.Producto.Categoria.Descripcion,
                    Stock = x.Stock, StockMinimo = x.StockMinimo,
                    PrecioCompra = x.PrecioUnidadCompra, PrecioVenta = x.PrecioUnidadVenta, Iniciado = x.Iniciado
                }).ToListAsync();
        }

        /// <summary>RF-12: productos en o bajo su stock minimo.</summary>
        public Task<int> ContarAlertasAsync(int idTienda)
        {
            var q = _db.ProductosTienda.Where(x => x.Activo && x.Iniciado && x.Stock <= x.StockMinimo);
            if (idTienda > 0) q = q.Where(x => x.IdTienda == idTienda);
            return q.CountAsync();
        }

        /// <summary>Productos de una tienda disponibles para vender (iniciados, con stock y precio).</summary>
        public async Task<List<StockFila>> ProductosVendiblesAsync(int idTienda)
        {
            var todos = await ConsultarStockAsync(idTienda, false, "");
            return todos.Where(x => x.Iniciado && x.Stock > 0 && x.PrecioVenta > 0).ToList();
        }

        // ---------- Asignacion de producto a tienda ----------
        public async Task<Resultado> GuardarAsignacionAsync(AsignacionFormulario f)
        {
            if (f == null) return Resultado.Error("Datos no validos.");
            if (f.IdProducto <= 0 || f.IdTienda <= 0) return Resultado.Error("Seleccione producto y tienda.");
            if (f.PrecioCompra < 0 || f.PrecioVenta <= 0) return Resultado.Error("Ingrese precios validos (el de venta debe ser mayor a cero).");
            if (f.PrecioVenta < f.PrecioCompra) return Resultado.Error("El precio de venta no puede ser menor al de compra.");
            if (f.StockMinimo < 0) return Resultado.Error("El stock minimo no puede ser negativo.");
            if (!await _db.Productos.AnyAsync(p => p.IdProducto == f.IdProducto && p.Activo)) return Resultado.Error("El producto no existe o esta inactivo.");
            if (!await _db.Tiendas.AnyAsync(t => t.IdTienda == f.IdTienda && t.Activo)) return Resultado.Error("La tienda no existe o esta inactiva.");

            var pt = await _db.ProductosTienda.FirstOrDefaultAsync(x => x.IdProducto == f.IdProducto && x.IdTienda == f.IdTienda);
            if (pt == null)
            {
                pt = new ProductoTienda { IdProducto = f.IdProducto, IdTienda = f.IdTienda };
                _db.ProductosTienda.Add(pt);
            }
            pt.PrecioUnidadCompra = f.PrecioCompra;
            pt.PrecioUnidadVenta = f.PrecioVenta;
            pt.StockMinimo = f.StockMinimo;
            pt.Activo = true;
            await _db.SaveChangesAsync();
            return Resultado.Ok("Producto asignado a la tienda. El stock se carga con una compra.", pt.IdProductoTienda);
        }

        public async Task<Resultado> QuitarAsignacionAsync(int idProductoTienda)
        {
            var pt = await _db.ProductosTienda.FirstOrDefaultAsync(x => x.IdProductoTienda == idProductoTienda);
            if (pt == null) return Resultado.Error("La asignacion no existe.");
            if (pt.Stock > 0) return Resultado.Error("No se puede quitar: el producto tiene stock en la tienda.");
            pt.Activo = false;
            await _db.SaveChangesAsync();
            return Resultado.Ok("Asignacion eliminada.");
        }

        // ---------- Ajustes (RF-11) ----------
        public static string ValidarAjuste(AjusteSolicitud a)
        {
            if (a == null) return "Datos no validos.";
            if (a.IdProducto <= 0 || a.IdTienda <= 0) return "Seleccione producto y tienda.";
            if (Array.IndexOf(TiposAjuste, a.TipoAjuste) < 0) return "Tipo de ajuste no valido.";
            if (a.Cantidad <= 0) return "La cantidad debe ser mayor a cero.";
            if (string.IsNullOrWhiteSpace(a.Detalle)) return "Indique el motivo del ajuste.";
            return null;
        }

        /// <summary>Variacion del stock: MERMA resta, DEVOLUCION suma, CORRECCION segun el sentido elegido.</summary>
        public static int CalcularVariacion(AjusteSolicitud a)
        {
            if (a.TipoAjuste == "MERMA") return -a.Cantidad;
            if (a.TipoAjuste == "DEVOLUCION") return a.Cantidad;
            return a.Incrementa ? a.Cantidad : -a.Cantidad;
        }

        public async Task<Resultado> RegistrarAjusteAsync(AjusteSolicitud a, int idUsuario)
        {
            string error = ValidarAjuste(a);
            if (error != null) return Resultado.Error(error);

            var pt = await _db.ProductosTienda.Include(x => x.Producto)
                .FirstOrDefaultAsync(x => x.IdProducto == a.IdProducto && x.IdTienda == a.IdTienda && x.Iniciado && x.Activo);
            if (pt == null) return Resultado.Error("El producto no tiene stock iniciado en la tienda.");

            int variacion = CalcularVariacion(a);
            if (pt.Stock + variacion < 0) return Resultado.Error("El ajuste dejaria el stock negativo.");

            pt.Stock += variacion;
            _db.Movimientos.Add(new MovimientoInventario
            {
                IdProducto = a.IdProducto, IdTienda = a.IdTienda, IdUsuario = idUsuario,
                TipoMovimiento = TipoMovimiento.Ajuste, Cantidad = variacion, StockResultante = pt.Stock,
                Motivo = a.TipoAjuste, Referencia = "AJUSTE MANUAL", Observacion = a.Detalle.Trim()
            });
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Resultado.Error("El stock cambio mientras registraba el ajuste. Intente nuevamente.");
            }
            string alerta = pt.Stock <= pt.StockMinimo ? pt.Producto.Nombre + " (stock " + pt.Stock + ", minimo " + pt.StockMinimo + ")" : null;
            return Resultado.Ok("Ajuste registrado correctamente.", 0, alerta);
        }

        // ---------- Kardex ----------
        public async Task<List<MovimientoFila>> MovimientosAsync(DateTime inicio, DateTime fin, int idTienda, string buscar, string tipo)
        {
            DateTime hasta = fin.Date.AddDays(1);
            var q = _db.Movimientos.AsNoTracking().Where(m => m.FechaRegistro >= inicio.Date && m.FechaRegistro < hasta);
            if (idTienda > 0) q = q.Where(m => m.IdTienda == idTienda);
            if (!string.IsNullOrWhiteSpace(tipo)) q = q.Where(m => m.TipoMovimiento == tipo);
            buscar = (buscar ?? "").Trim();
            if (buscar.Length > 0) q = q.Where(m => m.Producto.Nombre.Contains(buscar) || m.Producto.Codigo.Contains(buscar));

            return await q.OrderByDescending(m => m.FechaRegistro).ThenByDescending(m => m.IdMovimiento)
                .Select(m => new MovimientoFila
                {
                    Fecha = m.FechaRegistro, Tienda = m.Tienda.Nombre, Codigo = m.Producto.Codigo, Producto = m.Producto.Nombre,
                    Tipo = m.TipoMovimiento, Cantidad = m.Cantidad, StockResultante = m.StockResultante, Motivo = m.Motivo,
                    Referencia = m.Referencia, Observacion = m.Observacion, Usuario = m.Usuario.Nombres + " " + m.Usuario.Apellidos
                }).ToListAsync();
        }
    }
}
