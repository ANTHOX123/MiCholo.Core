using System;
using System.Collections.Generic;

namespace MiCholo.Negocio
{
    /// <summary>Configuracion de reglas de negocio (appsettings.json, seccion "Negocio").</summary>
    public class NegocioOpciones
    {
        /// <summary>Tasa de IGV de Peru: 18 % (16 % IGV + 2 % IPM).</summary>
        public decimal TasaIgv { get; set; } = 0.18m;
        /// <summary>Desde este monto una boleta exige identificar al cliente (norma SUNAT).</summary>
        public decimal MontoBoletaIdentificada { get; set; } = 700m;
    }

    public class Resultado
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; }
        public int Id { get; set; }
        /// <summary>Productos que quedaron en o bajo el stock minimo despues de la operacion (RF-12).</summary>
        public string Alertas { get; set; }

        public static Resultado Ok(string mensaje = "", int id = 0, string alertas = null)
        {
            return new Resultado { Exito = true, Mensaje = mensaje, Id = id, Alertas = alertas };
        }

        public static Resultado Error(string mensaje)
        {
            return new Resultado { Exito = false, Mensaje = mensaje };
        }
    }

    public class UsuarioListado
    {
        public int IdUsuario { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Correo { get; set; }
        public int IdTienda { get; set; }
        public string Tienda { get; set; }
        public int IdRol { get; set; }
        public string Rol { get; set; }
        public bool Activo { get; set; }
    }

    public class UsuarioFormulario
    {
        public int IdUsuario { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Correo { get; set; }
        /// <summary>Vacia al editar = no cambia la clave.</summary>
        public string Clave { get; set; }
        public int IdTienda { get; set; }
        public int IdRol { get; set; }
        public bool Activo { get; set; } = true;
    }

    public class SesionUsuario
    {
        public int IdUsuario { get; set; }
        public string NombreCompleto { get; set; }
        public string Correo { get; set; }
        public int IdRol { get; set; }
        public string Rol { get; set; }
        public int IdTienda { get; set; }
        public string Tienda { get; set; }
        public List<string> Controladores { get; set; } = new List<string>();
    }

    public class OpcionMenu
    {
        public string Menu { get; set; }
        public string IconoMenu { get; set; }
        public string Nombre { get; set; }
        public string Controlador { get; set; }
        public string Vista { get; set; }
        public string Icono { get; set; }
    }

    public class StockFila
    {
        public int IdProductoTienda { get; set; }
        public int IdProducto { get; set; }
        public int IdTienda { get; set; }
        public string Tienda { get; set; }
        public string Codigo { get; set; }
        public string Producto { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public int Stock { get; set; }
        public int StockMinimo { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public bool Iniciado { get; set; }

        public bool EnAlerta { get { return Iniciado && Stock <= StockMinimo; } }

        public string Estado
        {
            get
            {
                if (!Iniciado) return "SIN INICIAR";
                if (Stock <= 0) return "AGOTADO";
                if (Stock <= StockMinimo) return "STOCK BAJO";
                return "NORMAL";
            }
        }
    }

    public class AsignacionFormulario
    {
        public int IdProductoTienda { get; set; }
        public int IdProducto { get; set; }
        public int IdTienda { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public int StockMinimo { get; set; } = 5;
    }

    public class ItemVenta
    {
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
    }

    /// <summary>El navegador solo envia producto y cantidad: precios, IGV y stock los decide el servidor.</summary>
    public class VentaSolicitud
    {
        public int IdCliente { get; set; }
        public string TipoDocumento { get; set; }
        public decimal ImporteRecibido { get; set; }
        public List<ItemVenta> Items { get; set; } = new List<ItemVenta>();
    }

    public class ItemCompra
    {
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
    }

    public class CompraSolicitud
    {
        public int IdProveedor { get; set; }
        public int IdTienda { get; set; }
        public string TipoComprobante { get; set; }
        public List<ItemCompra> Items { get; set; } = new List<ItemCompra>();
    }

    public class AjusteSolicitud
    {
        public int IdProducto { get; set; }
        public int IdTienda { get; set; }
        /// <summary>MERMA (resta), DEVOLUCION (suma) o CORRECCION (segun Incrementa).</summary>
        public string TipoAjuste { get; set; }
        public int Cantidad { get; set; }
        public bool Incrementa { get; set; }
        public string Detalle { get; set; }
    }

    public class VentaFila
    {
        public int IdVenta { get; set; }
        public string Codigo { get; set; }
        public DateTime Fecha { get; set; }
        public string TipoDocumento { get; set; }
        public string Cliente { get; set; }
        public string DocumentoCliente { get; set; }
        public string Tienda { get; set; }
        public string Vendedor { get; set; }
        public int Unidades { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Igv { get; set; }
        public decimal Total { get; set; }
    }

    public class CompraFila
    {
        public int IdCompra { get; set; }
        public DateTime Fecha { get; set; }
        public string Proveedor { get; set; }
        public string Tienda { get; set; }
        public string TipoComprobante { get; set; }
        public string Usuario { get; set; }
        public decimal Total { get; set; }
    }

    public class MovimientoFila
    {
        public DateTime Fecha { get; set; }
        public string Tienda { get; set; }
        public string Codigo { get; set; }
        public string Producto { get; set; }
        public string Tipo { get; set; }
        public int Cantidad { get; set; }
        public int StockResultante { get; set; }
        public string Motivo { get; set; }
        public string Referencia { get; set; }
        public string Observacion { get; set; }
        public string Usuario { get; set; }
    }

    public class ExistenciaFila
    {
        public string Tienda { get; set; }
        public string Codigo { get; set; }
        public string Producto { get; set; }
        public string Descripcion { get; set; }
        public int Stock { get; set; }
        public int StockMinimo { get; set; }
        public string Estado { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        /// <summary>Stock x precio de compra.</summary>
        public decimal Valorizado { get; set; }
        public int VendidoUltimos30Dias { get; set; }
        /// <summary>Veces que se vendio el stock actual en 30 dias (null si no hay stock).</summary>
        public decimal? Rotacion { get; set; }
    }

    public class RentabilidadFila
    {
        public string Codigo { get; set; }
        public string Producto { get; set; }
        public int Unidades { get; set; }
        /// <summary>Ingreso sin IGV.</summary>
        public decimal IngresoNeto { get; set; }
        public decimal Costo { get; set; }
        public decimal Utilidad { get; set; }
        public decimal? MargenPorcentaje { get; set; }
    }
}
