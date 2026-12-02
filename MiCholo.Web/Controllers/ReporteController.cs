using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Negocio;
using MiCholo.Web.Models;

namespace MiCholo.Web.Controllers
{
    public class ReporteController : ControladorBase
    {
        private readonly ReporteService _reportes;
        private readonly CatalogoService _catalogo;
        private readonly UsuarioService _usuarios;

        public ReporteController(ReporteService reportes, CatalogoService catalogo, UsuarioService usuarios)
        {
            _reportes = reportes;
            _catalogo = catalogo;
            _usuarios = usuarios;
        }

        /// <summary>RF-15: existencias, valorizacion y rotacion.</summary>
        public async Task<IActionResult> Existencias(int idTienda = 0, string buscar = "")
        {
            int tienda = TiendaPermitida(idTienda);
            return View(new ReporteExistencias
            {
                IdTienda = tienda, Buscar = buscar, Tiendas = await _catalogo.ListarTiendasAsync(),
                Lista = await _reportes.ExistenciasAsync(tienda, buscar)
            });
        }

        /// <summary>RF-14: ventas por fecha, tienda, vendedor y producto.</summary>
        public async Task<IActionResult> Ventas(DateTime? inicio, DateTime? fin, int idTienda = 0, int idUsuario = 0, int idProducto = 0)
        {
            var modelo = new ReporteVentas
            {
                Inicio = Fecha(inicio, DateTime.Today.AddDays(-30)), Fin = Fecha(fin, DateTime.Today),
                IdTienda = TiendaPermitida(idTienda), IdUsuario = idUsuario, IdProducto = idProducto,
                Tiendas = await _catalogo.ListarTiendasAsync(),
                Vendedores = await _usuarios.ListarUsuariosAsync(),
                Productos = (await _catalogo.ListarProductosAsync()).Where(p => p.Activo).ToList()
            };
            modelo.Lista = await _reportes.VentasAsync(modelo.Inicio, modelo.Fin, modelo.IdTienda, idUsuario, idProducto);
            return View(modelo);
        }

        public async Task<IActionResult> Rentabilidad(DateTime? inicio, DateTime? fin, int idTienda = 0)
        {
            var modelo = new ReporteRentabilidad
            {
                Inicio = Fecha(inicio, DateTime.Today.AddDays(-30)), Fin = Fecha(fin, DateTime.Today),
                IdTienda = TiendaPermitida(idTienda), Tiendas = await _catalogo.ListarTiendasAsync()
            };
            modelo.Lista = await _reportes.RentabilidadAsync(modelo.Inicio, modelo.Fin, modelo.IdTienda);
            return View(modelo);
        }
    }
}
