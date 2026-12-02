using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Negocio;
using MiCholo.Web.Models;

namespace MiCholo.Web.Controllers
{
    public class AjusteController : ControladorBase
    {
        private readonly InventarioService _inventario;
        private readonly CatalogoService _catalogo;

        public AjusteController(InventarioService inventario, CatalogoService catalogo)
        {
            _inventario = inventario;
            _catalogo = catalogo;
        }

        private async Task<AjustePantalla> Pantalla(AjusteSolicitud actual)
        {
            return new AjustePantalla
            {
                Actual = actual,
                Stock = (await _inventario.ConsultarStockAsync(0, false, "")).Where(s => s.Iniciado).ToList(),
                Tiendas = (await _catalogo.ListarTiendasAsync()).Where(t => t.Activo).ToList()
            };
        }

        public async Task<IActionResult> Crear()
        {
            return View(await Pantalla(new AjusteSolicitud { TipoAjuste = "MERMA", Cantidad = 1 }));
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(AjusteSolicitud objeto)
        {
            var r = await _inventario.RegistrarAjusteAsync(objeto, IdUsuario);
            if (r.Exito)
            {
                TempData["Mensaje"] = r.Mensaje + (r.Alertas != null ? " Stock bajo: " + r.Alertas + "." : "");
                return RedirectToAction("Crear");
            }
            ViewBag.Error = r.Mensaje;
            return View("Crear", await Pantalla(objeto));
        }
    }
}
