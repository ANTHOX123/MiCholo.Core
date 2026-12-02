using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Entidades;
using MiCholo.Negocio;
using MiCholo.Web.Models;

namespace MiCholo.Web.Controllers
{
    public class TiendaController : ControladorBase
    {
        private readonly CatalogoService _servicio;
        public TiendaController(CatalogoService servicio) { _servicio = servicio; }

        public async Task<IActionResult> Crear(int id = 0)
        {
            return View(new Mantenedor<Tienda> { Lista = await _servicio.ListarTiendasAsync(), Actual = (id > 0 ? await _servicio.ObtenerTiendaAsync(id) : null) ?? new Tienda() });
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(Tienda objeto)
        {
            var r = await _servicio.GuardarTiendaAsync(objeto);
            if (r.Exito) return Redirigir("Crear", r.Mensaje, true);
            ViewBag.Error = r.Mensaje;
            return View("Crear", new Mantenedor<Tienda> { Lista = await _servicio.ListarTiendasAsync(), Actual = objeto });
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var r = await _servicio.DesactivarTiendaAsync(id);
            return Redirigir("Crear", r.Mensaje, r.Exito);
        }
    }
}
