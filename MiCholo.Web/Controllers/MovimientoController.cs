using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Negocio;
using MiCholo.Web.Models;

namespace MiCholo.Web.Controllers
{
    public class MovimientoController : ControladorBase
    {
        private readonly InventarioService _inventario;
        private readonly CatalogoService _catalogo;

        public MovimientoController(InventarioService inventario, CatalogoService catalogo)
        {
            _inventario = inventario;
            _catalogo = catalogo;
        }

        /// <summary>Kardex: entradas, salidas y ajustes por producto y tienda.</summary>
        public async Task<IActionResult> Consultar(DateTime? inicio, DateTime? fin, int idTienda = 0, string buscar = "", string tipo = "")
        {
            var modelo = new ConsultaMovimientos
            {
                Inicio = Fecha(inicio, DateTime.Today.AddDays(-30)), Fin = Fecha(fin, DateTime.Today),
                IdTienda = TiendaPermitida(idTienda), Buscar = buscar, Tipo = tipo,
                Tiendas = await _catalogo.ListarTiendasAsync()
            };
            modelo.Lista = await _inventario.MovimientosAsync(modelo.Inicio, modelo.Fin, modelo.IdTienda, buscar, tipo);
            return View(modelo);
        }
    }
}
