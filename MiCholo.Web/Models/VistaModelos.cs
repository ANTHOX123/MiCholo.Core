using System;
using System.Collections.Generic;
using MiCholo.Entidades;
using MiCholo.Negocio;

namespace MiCholo.Web.Models
{
    /// <summary>Pantalla de mantenimiento: lista a un lado y formulario al otro.</summary>
    public class Mantenedor<T>
    {
        public List<T> Lista { get; set; } = new List<T>();
        public T Actual { get; set; }
    }

    public class UsuarioPantalla
    {
        public List<UsuarioListado> Lista { get; set; }
        public UsuarioFormulario Actual { get; set; }
        public List<Rol> Roles { get; set; }
        public List<Tienda> Tiendas { get; set; }
    }

    public class ProductoPantalla
    {
        public List<Producto> Lista { get; set; }
        public Producto Actual { get; set; }
        public List<Categoria> Categorias { get; set; }
    }

    public class AsignarPantalla
    {
        public List<StockFila> Asignaciones { get; set; }
        public AsignacionFormulario Actual { get; set; }
        public List<Producto> Productos { get; set; }
        public List<Tienda> Tiendas { get; set; }
    }

    public class PermisosPantalla
    {
        public List<Rol> Roles { get; set; }
        public int IdRol { get; set; }
        public List<Permiso> Permisos { get; set; } = new List<Permiso>();
    }

    public class VentaPantalla
    {
        public List<StockFila> Productos { get; set; }
        public List<Cliente> Clientes { get; set; }
        public string Tienda { get; set; }
        public decimal TasaIgv { get; set; }
        public decimal MontoBoletaIdentificada { get; set; }
    }

    public class CompraPantalla
    {
        public List<Proveedor> Proveedores { get; set; }
        public List<Tienda> Tiendas { get; set; }
        public List<StockFila> Asignaciones { get; set; }
    }

    public class FiltroFechas
    {
        public DateTime Inicio { get; set; }
        public DateTime Fin { get; set; }
        public int IdTienda { get; set; }
        public List<Tienda> Tiendas { get; set; }
    }

    public class ConsultaVentas : FiltroFechas
    {
        public string Codigo { get; set; }
        public string Documento { get; set; }
        public string Nombres { get; set; }
        public List<VentaFila> Lista { get; set; }
    }

    public class ConsultaCompras : FiltroFechas
    {
        public int IdProveedor { get; set; }
        public List<Proveedor> Proveedores { get; set; }
        public List<CompraFila> Lista { get; set; }
    }

    public class ConsultaStock
    {
        public int IdTienda { get; set; }
        public string Buscar { get; set; }
        public bool SoloAlertas { get; set; }
        public List<Tienda> Tiendas { get; set; }
        public List<StockFila> Lista { get; set; }
    }

    public class ConsultaMovimientos : FiltroFechas
    {
        public string Buscar { get; set; }
        public string Tipo { get; set; }
        public List<MovimientoFila> Lista { get; set; }
    }

    public class AjustePantalla
    {
        public AjusteSolicitud Actual { get; set; }
        public List<StockFila> Stock { get; set; }
        public List<Tienda> Tiendas { get; set; }
    }

    public class ReporteExistencias
    {
        public int IdTienda { get; set; }
        public string Buscar { get; set; }
        public List<Tienda> Tiendas { get; set; }
        public List<ExistenciaFila> Lista { get; set; }
    }

    public class ReporteVentas : FiltroFechas
    {
        public int IdUsuario { get; set; }
        public int IdProducto { get; set; }
        public List<UsuarioListado> Vendedores { get; set; }
        public List<Producto> Productos { get; set; }
        public List<VentaFila> Lista { get; set; }
    }

    public class ReporteRentabilidad : FiltroFechas
    {
        public List<RentabilidadFila> Lista { get; set; }
    }

    public class Tablero
    {
        public string Nombre { get; set; }
        public string Rol { get; set; }
        public int VentasHoy { get; set; }
        public decimal TotalHoy { get; set; }
        public int Alertas { get; set; }
        public int Productos { get; set; }
        public List<StockFila> StockBajo { get; set; }
    }
}
