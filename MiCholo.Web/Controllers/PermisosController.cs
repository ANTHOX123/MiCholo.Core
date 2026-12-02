using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Negocio;
using MiCholo.Web.Models;

namespace MiCholo.Web.Controllers
{
    public class PermisosController : ControladorBase
    {
        private readonly UsuarioService _servicio;
        public PermisosController(UsuarioService servicio) { _servicio = servicio; }

        public async Task<IActionResult> Crear(int idRol = 0)
        {
            var roles = await _servicio.ListarRolesAsync();
            if (idRol == 0 && roles.Count > 0) idRol = roles[0].IdRol;
            return View(new PermisosPantalla { Roles = roles, IdRol = idRol, Permisos = idRol > 0 ? await _servicio.ListarPermisosAsync(idRol) : new() });
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(int idRol, int[] activos)
        {
            var r = await _servicio.GuardarPermisosAsync(idRol, activos);
            TempData[r.Exito ? "Mensaje" : "Error"] = r.Mensaje;
            return RedirectToAction("Crear", new { idRol });
        }
    }
}
