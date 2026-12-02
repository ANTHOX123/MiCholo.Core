using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MiCholo.Datos;
using MiCholo.Entidades;

namespace MiCholo.Negocio
{
    /// <summary>RF-06 a RF-08 y RF-10: registro de ventas con IGV, salida automatica de stock y comprobante.</summary>
    public class VentaService
    {
        public static readonly string[] TiposDocumento = { "Boleta", "Factura", "Comprobante interno" };

        private readonly MiCholoContext _db;
        private readonly NegocioOpciones _opciones;

        public VentaService(MiCholoContext db, NegocioOpciones opciones)
        {
            _db = db;
            _opciones = opciones;
        }

        /// <summary>
        /// Registra la venta en una sola transaccion: valida, calcula el IGV, descuenta el stock y escribe el kardex.
        /// Si algo falla no queda ni venta ni cambio de stock (CP-12).
        /// </summary>
        public async Task<Resultado> RegistrarAsync(VentaSolicitud s, int idUsuario, int idTienda)
        {
            if (s == null || s.Items == null || s.Items.Count == 0) return Resultado.Error("Agregue al menos un producto.");
            if (Array.IndexOf(TiposDocumento, s.TipoDocumento) < 0) return Resultado.Error("Tipo de documento no valido.");
            if (s.Items.Any(i => i.Cantidad <= 0)) return Resultado.Error("Las cantidades deben ser mayores a cero.");

            // un mismo producto repetido se suma
            var items = s.Items.GroupBy(i => i.IdProducto).Select(g => new ItemVenta { IdProducto = g.Key, Cantidad = g.Sum(x => x.Cantidad) }).ToList();

            var cliente = await _db.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.IdCliente == s.IdCliente && c.Activo);
            if (cliente == null) return Resultado.Error("Seleccione un cliente.");
            if (s.TipoDocumento == "Factura" && cliente.TipoDocumento != "RUC") return Resultado.Error("La factura requiere un cliente con RUC.");

            using (var tx = await _db.Database.BeginTransactionAsync())
            {
                var ids = items.Select(i => i.IdProducto).ToList();
                var existencias = await _db.ProductosTienda.Include(x => x.Producto)
                    .Where(x => x.IdTienda == idTienda && ids.Contains(x.IdProducto)).ToListAsync();

                var venta = new Venta
                {
                    IdTienda = idTienda, IdUsuario = idUsuario, IdCliente = cliente.IdCliente, TipoDocumento = s.TipoDocumento,
                    CantidadProducto = items.Count, CantidadTotal = items.Sum(i => i.Cantidad)
                };
                var movimientos = new List<MovimientoInventario>();
                var alertas = new List<string>();
                decimal total = 0m;

                foreach (var item in items)
                {
                    var pt = existencias.FirstOrDefault(x => x.IdProducto == item.IdProducto);
                    if (pt == null || !pt.Activo || !pt.Iniciado || !pt.Producto.Activo)
                        return Resultado.Error("Un producto no esta disponible en esta tienda.");
                    if (pt.PrecioUnidadVenta <= 0) return Resultado.Error("El producto " + pt.Producto.Nombre + " no tiene precio de venta.");
                    if (pt.Stock < item.Cantidad)
                        return Resultado.Error("Stock insuficiente de " + pt.Producto.Nombre + ": disponible " + pt.Stock + ", solicitado " + item.Cantidad + ".");

                    decimal importe = Math.Round(pt.PrecioUnidadVenta * item.Cantidad, 2, MidpointRounding.AwayFromZero);
                    total += importe;
                    pt.Stock -= item.Cantidad;

                    venta.Detalles.Add(new DetalleVenta
                    {
                        IdProducto = item.IdProducto, Cantidad = item.Cantidad, PrecioUnidad = pt.PrecioUnidadVenta,
                        CostoUnidad = pt.PrecioUnidadCompra, ImporteTotal = importe
                    });
                    movimientos.Add(new MovimientoInventario
                    {
                        IdProducto = item.IdProducto, IdTienda = idTienda, IdUsuario = idUsuario,
                        TipoMovimiento = TipoMovimiento.Salida, Cantidad = -item.Cantidad, StockResultante = pt.Stock,
                        Motivo = "VENTA"
                    });
                    if (pt.Stock <= pt.StockMinimo) alertas.Add(pt.Producto.Nombre + " (" + pt.Stock + ")");
                }

                if (s.TipoDocumento == "Boleta" && total >= _opciones.MontoBoletaIdentificada && cliente.NumeroDocumento == CatalogoService.ClienteVarios)
                    return Resultado.Error("Una boleta desde S/ " + Calculos.Texto(_opciones.MontoBoletaIdentificada) + " requiere identificar al cliente.");
                if (s.ImporteRecibido < total) return Resultado.Error("El monto de pago es menor al total.");

                decimal subtotal, igv;
                Calculos.SepararIgv(total, _opciones.TasaIgv, out subtotal, out igv);
                venta.Subtotal = subtotal; venta.Igv = igv; venta.TotalCosto = total;
                venta.ImporteRecibido = s.ImporteRecibido; venta.ImporteCambio = s.ImporteRecibido - total;

                venta.ValorCodigo = (await _db.Ventas.Select(v => (int?)v.ValorCodigo).MaxAsync() ?? 0) + 1;
                venta.Codigo = Prefijo(s.TipoDocumento) + venta.ValorCodigo.ToString("D8");
                foreach (var m in movimientos) { m.Referencia = venta.Codigo; _db.Movimientos.Add(m); }
                _db.Ventas.Add(venta);

                try
                {
                    await _db.SaveChangesAsync();
                    await tx.CommitAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    return Resultado.Error("El stock cambio mientras registraba la venta. Revise las cantidades e intente nuevamente.");
                }
                catch (DbUpdateException)
                {
                    return Resultado.Error("No se pudo registrar la venta. Intente nuevamente.");
                }
                return Resultado.Ok("Venta registrada.", venta.IdVenta, alertas.Count > 0 ? string.Join(", ", alertas) : null);
            }
        }

        private static string Prefijo(string tipo)
        {
            if (tipo == "Factura") return "F001-";
            if (tipo == "Boleta") return "B001-";
            return "I001-";
        }

        public async Task<List<VentaFila>> ListarAsync(DateTime inicio, DateTime fin, int idTienda, string codigo, string documento, string nombres)
        {
            DateTime hasta = fin.Date.AddDays(1);
            var q = _db.Ventas.AsNoTracking().Where(v => v.Activo && v.FechaRegistro >= inicio.Date && v.FechaRegistro < hasta);
            if (idTienda > 0) q = q.Where(v => v.IdTienda == idTienda);
            codigo = (codigo ?? "").Trim(); documento = (documento ?? "").Trim(); nombres = (nombres ?? "").Trim();
            if (codigo.Length > 0) q = q.Where(v => v.Codigo.Contains(codigo));
            if (documento.Length > 0) q = q.Where(v => v.Cliente.NumeroDocumento.Contains(documento));
            if (nombres.Length > 0) q = q.Where(v => v.Cliente.Nombre.Contains(nombres));

            return await q.OrderByDescending(v => v.FechaRegistro)
                .Select(v => new VentaFila
                {
                    IdVenta = v.IdVenta, Codigo = v.Codigo, Fecha = v.FechaRegistro, TipoDocumento = v.TipoDocumento,
                    Cliente = v.Cliente.Nombre, DocumentoCliente = v.Cliente.NumeroDocumento, Tienda = v.Tienda.Nombre,
                    Vendedor = v.Usuario.Nombres + " " + v.Usuario.Apellidos, Unidades = v.CantidadTotal,
                    Subtotal = v.Subtotal, Igv = v.Igv, Total = v.TotalCosto
                }).ToListAsync();
        }

        /// <summary>Venta completa para el comprobante (RF-08).</summary>
        public Task<Venta> ObtenerDetalleAsync(int idVenta)
        {
            return _db.Ventas.AsNoTracking()
                .Include(v => v.Tienda).Include(v => v.Usuario).Include(v => v.Cliente)
                .Include(v => v.Detalles).ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(v => v.IdVenta == idVenta);
        }
    }
}
