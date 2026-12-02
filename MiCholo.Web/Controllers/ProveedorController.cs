using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Entidades;
using MiCholo.Negocio;
using MiCholo.Web.Models;

namespace MiCholo.Web.Controllers
{
    public class ProveedorController : ControladorBase
    {
        private readonly CatalogoService _servicio;
        public ProveedorController(CatalogoService servicio) { _servicio = servicio; }

        public async Task<IActionResult> Crear(int id = 0)
        {
            return View(new Mantenedor<Proveedor> { Lista = await _servicio.ListarProveedoresAsync(), Actual = (id > 0 ? await _servicio.ObtenerProveedorAsync(id) : null) ?? new Proveedor() });
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(Proveedor objeto)
        {
            var r = await _servicio.GuardarProveedorAsync(objeto);
            if (r.Exito) return Redirigir("Crear", r.Mensaje, true);
            ViewBag.Error = r.Mensaje;
            return View("Crear", new Mantenedor<Proveedor> { Lista = await _servicio.ListarProveedoresAsync(), Actual = objeto });
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var r = await _servicio.DesactivarProveedorAsync(id);
            return Redirigir("Crear", r.Mensaje, r.Exito);
        }
    }
}
