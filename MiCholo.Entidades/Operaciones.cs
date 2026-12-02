using System;
using System.Collections.Generic;

namespace MiCholo.Entidades
{
    public class Compra
    {
        public int IdCompra { get; set; }
        public int IdUsuario { get; set; }
        public int IdProveedor { get; set; }
        public int IdTienda { get; set; }
        public decimal TotalCosto { get; set; }
        public string TipoComprobante { get; set; } = "Boleta"; //redirige a un apartado para visualizar su boleta 
        public bool Activo { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public Usuario Usuario { get; set; }
        public Proveedor Proveedor { get; set; }
        public Tienda Tienda { get; set; }
        public ICollection<DetalleCompra> Detalles { get; set; } = new List<DetalleCompra>();
    }

    public class DetalleCompra
    {
        public int IdDetalleCompra { get; set; }
        public int IdCompra { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitarioCompra { get; set; }
        public decimal PrecioUnitarioVenta { get; set; }
        public decimal TotalCosto { get; set; }

        public Compra Compra { get; set; }
        public Producto Producto { get; set; }
    }

    /// <summary>Venta. TotalCosto = Subtotal + Igv; el precio de venta ya incluye IGV (RF-07).</summary>
    public class Venta
    {
        public int IdVenta { get; set; }
        public string Codigo { get; set; }
        public int ValorCodigo { get; set; }
        public int IdTienda { get; set; }
        public int IdUsuario { get; set; }
        public int IdCliente { get; set; }
        public string TipoDocumento { get; set; }
        public int CantidadProducto { get; set; }
        public int CantidadTotal { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Igv { get; set; }
        public decimal TotalCosto { get; set; }
        public decimal ImporteRecibido { get; set; }
        public decimal ImporteCambio { get; set; }
        public bool Activo { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public Tienda Tienda { get; set; }
        public Usuario Usuario { get; set; }
        public Cliente Cliente { get; set; }
        public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    }

    public class DetalleVenta
    {
        public int IdDetalleVenta { get; set; }
        public int IdVenta { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnidad { get; set; }
        /// <summary>Costo vigente al vender, para el reporte de rentabilidad.</summary>
        public decimal CostoUnidad { get; set; }
        public decimal ImporteTotal { get; set; }

        public Venta Venta { get; set; }
        public Producto Producto { get; set; }
    }

    public static class TipoMovimiento
    {
        public const string Entrada = "ENTRADA";
        public const string Salida = "SALIDA";
        public const string Ajuste = "AJUSTE";
    }

    /// <summary>Kardex: Cantidad lleva signo (positiva suma al stock, negativa resta) (RF-09, RF-10, RF-11).</summary>
    public class MovimientoInventario
    {
        public int IdMovimiento { get; set; }
        public int IdProducto { get; set; }
        public int IdTienda { get; set; }
        public int IdUsuario { get; set; }
        public string TipoMovimiento { get; set; }
        public int Cantidad { get; set; }
        public int StockResultante { get; set; }
        public string Motivo { get; set; }
        public string Referencia { get; set; }
        public string Observacion { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public Producto Producto { get; set; }
        public Tienda Tienda { get; set; }
        public Usuario Usuario { get; set; }
    }
}
