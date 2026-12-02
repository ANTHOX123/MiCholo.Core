using System;
using System.Collections.Generic;

namespace MiCholo.Entidades
{
    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }

    public class Cliente
    {
        public int IdCliente { get; set; }
        public string TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public bool Activo { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }

    public class Proveedor
    {
        public int IdProveedor { get; set; }
        public string Ruc { get; set; }
        public string RazonSocial { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Direccion { get; set; }
        public bool Activo { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }

    public class Producto
    {
        public int IdProducto { get; set; }
        /// <summary>Codigo correlativo generado por el sistema (6 digitos).</summary>
        public string Codigo { get; set; }
        public int ValorCodigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int IdCategoria { get; set; }
        public bool Activo { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public Categoria Categoria { get; set; }
    }

    /// <summary>Existencias de un producto en una tienda (RF-12, RF-13).</summary>
    public class ProductoTienda
    {
        public int IdProductoTienda { get; set; }
        public int IdProducto { get; set; }
        public int IdTienda { get; set; }
        public decimal PrecioUnidadCompra { get; set; }
        /// <summary>Precio de venta al publico, incluye IGV.</summary>
        public decimal PrecioUnidadVenta { get; set; }
        public int Stock { get; set; }
        public int StockMinimo { get; set; } = 5;
        public bool Iniciado { get; set; }
        public bool Activo { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        /// <summary>Control de concurrencia: si dos ventas tocan la misma fila, la segunda se rechaza y reintenta.</summary>
        public byte[] RowVersion { get; set; }

        public Producto Producto { get; set; }
        public Tienda Tienda { get; set; }
    }
}
