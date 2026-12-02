using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Negocio;
using MiCholo.Web.Models;

namespace MiCholo.Web.Controllers
{
    public class StockController : ControladorBase
    {
        private readonly InventarioService _inventario;
        private readonly CatalogoService _catalogo;

        public StockController(InventarioService inventario, CatalogoService catalogo)
        {
            _inventario = inventario;
            _catalogo = catalogo;
        }

        /// <summary>RF-13: stock en tiempo real.</summary>
        public async Task<IActionResult> Consultar(int idTienda = 0, string buscar = "")
        {
            int tienda = TiendaPermitida(idTienda);
            return View(new ConsultaStock
            {
                IdTienda = tienda, Buscar = buscar, SoloAlertas = false,
                Tiendas = await _catalogo.ListarTiendasAsync(), Lista = await _inventario.ConsultarStockAsync(tienda, false, buscar)
            });
        }

        /// <summary>RF-12: productos en o bajo el stock minimo.</summary>
        public async Task<IActionResult> Alertas(int idTienda = 0)
        {
            int tienda = TiendaPermitida(idTienda);
            return View(new ConsultaStock
            {
                IdTienda = tienda, SoloAlertas = true,
                Tiendas = await _catalogo.ListarTiendasAsync(), Lista = await _inventario.ConsultarStockAsync(tienda, true, "")
            });
        }
    }
}
