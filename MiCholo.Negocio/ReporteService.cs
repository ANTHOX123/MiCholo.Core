using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MiCholo.Datos;

namespace MiCholo.Negocio
{
    /// <summary>RF-14 y RF-15: reportes de ventas, existencias y rentabilidad.</summary>
    public class ReporteService
    {
        private readonly MiCholoContext _db;
        private readonly NegocioOpciones _opciones;

        public ReporteService(MiCholoContext db, NegocioOpciones opciones)
        {
            _db = db;
            _opciones = opciones;
        }

        /// <summary>RF-15: existencias, valorizacion y rotacion de los ultimos 30 dias.</summary>
        public async Task<List<ExistenciaFila>> ExistenciasAsync(int idTienda, string buscar)
        {
            var stock = await new InventarioService(_db).ConsultarStockAsync(idTienda, false, buscar);
            DateTime desde = DateTime.Now.Date.AddDays(-30);

            var vendidos = await _db.DetallesVenta.AsNoTracking()
                .Where(d => d.Venta.Activo && d.Venta.FechaRegistro >= desde)
                .Select(d => new { d.Venta.IdTienda, d.IdProducto, d.Cantidad }).ToListAsync();
            var porProducto = vendidos.GroupBy(v => new { v.IdTienda, v.IdProducto }).ToDictionary(g => g.Key, g => g.Sum(x => x.Cantidad));

            return stock.Select(s =>
            {
                int v;
                porProducto.TryGetValue(new { s.IdTienda, s.IdProducto }, out v);
                return new ExistenciaFila
                {
                    Tienda = s.Tienda, Codigo = s.Codigo, Producto = s.Producto, Descripcion = s.Descripcion,
                    Stock = s.Stock, StockMinimo = s.StockMinimo, Estado = s.Estado,
                    PrecioCompra = s.PrecioCompra, PrecioVenta = s.PrecioVenta,
                    Valorizado = s.Stock * s.PrecioCompra, VendidoUltimos30Dias = v,
                    Rotacion = s.Stock > 0 ? Math.Round((decimal)v / s.Stock, 2) : (decimal?)null
                };
            }).ToList();
        }

        /// <summary>RF-14: ventas por fecha, tienda, vendedor y producto.</summary>
        public async Task<List<VentaFila>> VentasAsync(DateTime inicio, DateTime fin, int idTienda, int idUsuario, int idProducto)
        {
            DateTime hasta = fin.Date.AddDays(1);
            var q = _db.Ventas.AsNoTracking().Where(v => v.Activo && v.FechaRegistro >= inicio.Date && v.FechaRegistro < hasta);
            if (idTienda > 0) q = q.Where(v => v.IdTienda == idTienda);
            if (idUsuario > 0) q = q.Where(v => v.IdUsuario == idUsuario);
            if (idProducto > 0) q = q.Where(v => v.Detalles.Any(d => d.IdProducto == idProducto));

            return await q.OrderByDescending(v => v.FechaRegistro)
                .Select(v => new VentaFila
                {
                    IdVenta = v.IdVenta, Codigo = v.Codigo, Fecha = v.FechaRegistro, TipoDocumento = v.TipoDocumento,
                    Cliente = v.Cliente.Nombre, DocumentoCliente = v.Cliente.NumeroDocumento, Tienda = v.Tienda.Nombre,
                    Vendedor = v.Usuario.Nombres + " " + v.Usuario.Apellidos, Unidades = v.CantidadTotal,
                    Subtotal = v.Subtotal, Igv = v.Igv, Total = v.TotalCosto
                }).ToListAsync();
        }

        /// <summary>Utilidad por producto: ingreso sin IGV menos el costo vigente al vender.</summary>
        public async Task<List<RentabilidadFila>> RentabilidadAsync(DateTime inicio, DateTime fin, int idTienda)
        {
            DateTime hasta = fin.Date.AddDays(1);
            var q = _db.DetallesVenta.AsNoTracking()
                .Where(d => d.Venta.Activo && d.Venta.FechaRegistro >= inicio.Date && d.Venta.FechaRegistro < hasta);
            if (idTienda > 0) q = q.Where(d => d.Venta.IdTienda == idTienda);

            var filas = await q.Select(d => new { d.IdProducto, d.Producto.Codigo, d.Producto.Nombre, d.Cantidad, d.ImporteTotal, d.CostoUnidad }).ToListAsync();
            return filas.GroupBy(f => new { f.IdProducto, f.Codigo, f.Nombre })
                .Select(g =>
                {
                    decimal ingreso = Math.Round(g.Sum(x => x.ImporteTotal) / (1m + _opciones.TasaIgv), 2, MidpointRounding.AwayFromZero);
                    decimal costo = g.Sum(x => x.Cantidad * x.CostoUnidad);
                    return new RentabilidadFila
                    {
                        Codigo = g.Key.Codigo, Producto = g.Key.Nombre, Unidades = g.Sum(x => x.Cantidad),
                        IngresoNeto = ingreso, Costo = costo, Utilidad = ingreso - costo,
                        MargenPorcentaje = ingreso > 0 ? Math.Round((ingreso - costo) / ingreso * 100m, 2) : (decimal?)null
                    };
                })
                .OrderByDescending(r => r.Utilidad).ToList();
        }
    }
}
