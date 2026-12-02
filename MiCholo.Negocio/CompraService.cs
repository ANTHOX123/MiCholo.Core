using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MiCholo.Datos;
using MiCholo.Entidades;

namespace MiCholo.Negocio
{
    /// <summary>RF-09: entrada de inventario mediante compras a proveedores.</summary>
    public class CompraService
    {
        public static readonly string[] TiposComprobante = { "Boleta", "Factura", "Guia de remision" };

        private readonly MiCholoContext _db;

        public CompraService(MiCholoContext db) { _db = db; }

        public async Task<Resultado> RegistrarAsync(CompraSolicitud s, int idUsuario)
        {
            if (s == null || s.Items == null || s.Items.Count == 0) return Resultado.Error("Agregue al menos un producto.");
            if (Array.IndexOf(TiposComprobante, s.TipoComprobante) < 0) return Resultado.Error("Tipo de comprobante no valido.");
            if (s.Items.Any(i => i.Cantidad <= 0)) return Resultado.Error("Las cantidades deben ser mayores a cero.");
            if (s.Items.Any(i => i.PrecioCompra < 0 || i.PrecioVenta <= 0)) return Resultado.Error("Ingrese precios validos.");
            if (s.Items.Any(i => i.PrecioVenta < i.PrecioCompra)) return Resultado.Error("El precio de venta no puede ser menor al de compra.");
            if (!await _db.Proveedores.AnyAsync(p => p.IdProveedor == s.IdProveedor && p.Activo)) return Resultado.Error("Seleccione un proveedor.");
            if (!await _db.Tiendas.AnyAsync(t => t.IdTienda == s.IdTienda && t.Activo)) return Resultado.Error("Seleccione una tienda.");

            // un mismo producto repetido se suma y toma los ultimos precios
            var items = s.Items.GroupBy(i => i.IdProducto)
                .Select(g => new ItemCompra { IdProducto = g.Key, Cantidad = g.Sum(x => x.Cantidad), PrecioCompra = g.Last().PrecioCompra, PrecioVenta = g.Last().PrecioVenta })
                .ToList();

            using (var tx = await _db.Database.BeginTransactionAsync())
            {
                var ids = items.Select(i => i.IdProducto).ToList();
                var existencias = await _db.ProductosTienda.Include(x => x.Producto)
                    .Where(x => x.IdTienda == s.IdTienda && x.Activo && ids.Contains(x.IdProducto)).ToListAsync();

                var compra = new Compra { IdUsuario = idUsuario, IdProveedor = s.IdProveedor, IdTienda = s.IdTienda, TipoComprobante = s.TipoComprobante };
                foreach (var item in items)
                {
                    var pt = existencias.FirstOrDefault(x => x.IdProducto == item.IdProducto);
                    if (pt == null) return Resultado.Error("Un producto no esta asignado a la tienda. Asignelo primero en Compras > Asignar producto a Tienda.");
                    decimal totalLinea = Math.Round(item.PrecioCompra * item.Cantidad, 2, MidpointRounding.AwayFromZero);
                    compra.Detalles.Add(new DetalleCompra
                    {
                        IdProducto = item.IdProducto, Cantidad = item.Cantidad,
                        PrecioUnitarioCompra = item.PrecioCompra, PrecioUnitarioVenta = item.PrecioVenta, TotalCosto = totalLinea
                    });
                    compra.TotalCosto += totalLinea;
                    pt.Stock += item.Cantidad;
                    pt.PrecioUnidadCompra = item.PrecioCompra;
                    pt.PrecioUnidadVenta = item.PrecioVenta;
                    pt.Iniciado = true;
                }
                _db.Compras.Add(compra);

                try
                {
                    await _db.SaveChangesAsync(); // primero la compra, para conocer su numero

                    foreach (var item in items)
                    {
                        var pt = existencias.First(x => x.IdProducto == item.IdProducto);
                        _db.Movimientos.Add(new MovimientoInventario
                        {
                            IdProducto = item.IdProducto, IdTienda = s.IdTienda, IdUsuario = idUsuario,
                            TipoMovimiento = TipoMovimiento.Entrada, Cantidad = item.Cantidad, StockResultante = pt.Stock,
                            Motivo = "COMPRA", Referencia = "COMPRA " + compra.IdCompra.ToString("D6")
                        });
                    }
                    await _db.SaveChangesAsync();
                    await tx.CommitAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    return Resultado.Error("El stock cambio mientras registraba la compra. Intente nuevamente.");
                }
                catch (DbUpdateException)
                {
                    return Resultado.Error("No se pudo registrar la compra. Intente nuevamente.");
                }
                return Resultado.Ok("Compra registrada.", compra.IdCompra);
            }
        }

        public async Task<List<CompraFila>> ListarAsync(DateTime inicio, DateTime fin, int idProveedor, int idTienda)
        {
            DateTime hasta = fin.Date.AddDays(1);
            var q = _db.Compras.AsNoTracking().Where(c => c.Activo && c.FechaRegistro >= inicio.Date && c.FechaRegistro < hasta);
            if (idProveedor > 0) q = q.Where(c => c.IdProveedor == idProveedor);
            if (idTienda > 0) q = q.Where(c => c.IdTienda == idTienda);
            return await q.OrderByDescending(c => c.FechaRegistro)
                .Select(c => new CompraFila
                {
                    IdCompra = c.IdCompra, Fecha = c.FechaRegistro, Proveedor = c.Proveedor.RazonSocial, Tienda = c.Tienda.Nombre,
                    TipoComprobante = c.TipoComprobante, Usuario = c.Usuario.Nombres + " " + c.Usuario.Apellidos, Total = c.TotalCosto
                }).ToListAsync();
        }

        public Task<Compra> ObtenerDetalleAsync(int idCompra)
        {
            return _db.Compras.AsNoTracking()
                .Include(c => c.Proveedor).Include(c => c.Tienda).Include(c => c.Usuario)
                .Include(c => c.Detalles).ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(c => c.IdCompra == idCompra);
        }
    }
}
