using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Entidades;
using MiCholo.Negocio;
using MiCholo.Web.Models;

namespace MiCholo.Web.Controllers
{
    public class RolController : ControladorBase
    {
        private readonly UsuarioService _servicio;
        public RolController(UsuarioService servicio) { _servicio = servicio; }

        public async Task<IActionResult> Crear(int id = 0)
        {
            return View(new Mantenedor<Rol> { Lista = await _servicio.ListarRolesAsync(), Actual = (id > 0 ? await _servicio.ObtenerRolAsync(id) : null) ?? new Rol() });
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(Rol objeto)
        {
            var r = await _servicio.GuardarRolAsync(objeto);
            if (r.Exito) return Redirigir("Crear", r.Mensaje, true);
            ViewBag.Error = r.Mensaje;
            return View("Crear", new Mantenedor<Rol> { Lista = await _servicio.ListarRolesAsync(), Actual = objeto });
        }
    }
}
