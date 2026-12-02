using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Negocio;
using MiCholo.Web.Models;

namespace MiCholo.Web.Controllers
{
    public class UsuarioController : ControladorBase
    {
        private readonly UsuarioService _servicio;
        private readonly CatalogoService _catalogo;

        public UsuarioController(UsuarioService servicio, CatalogoService catalogo)
        {
            _servicio = servicio;
            _catalogo = catalogo;
        }

        private async Task<UsuarioPantalla> Pantalla(UsuarioFormulario actual)
        {
            return new UsuarioPantalla
            {
                Lista = await _servicio.ListarUsuariosAsync(),
                Actual = actual,
                Roles = (await _servicio.ListarRolesAsync()).FindAll(r => r.Activo),
                Tiendas = (await _catalogo.ListarTiendasAsync()).FindAll(t => t.Activo)
            };
        }

        public async Task<IActionResult> Crear(int id = 0)
        {
            return View(await Pantalla((id > 0 ? await _servicio.ObtenerFormularioAsync(id) : null) ?? new UsuarioFormulario()));
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(UsuarioFormulario objeto)
        {
            var r = await _servicio.GuardarUsuarioAsync(objeto);
            if (r.Exito) return Redirigir("Crear", r.Mensaje, true);
            ViewBag.Error = r.Mensaje;
            objeto.Clave = null; // la clave nunca vuelve al navegador
            return View("Crear", await Pantalla(objeto));
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var r = await _servicio.DesactivarUsuarioAsync(id, IdUsuario);
            return Redirigir("Crear", r.Mensaje, r.Exito);
        }
    }
}
