using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Entidades;
using MiCholo.Negocio;
using MiCholo.Web.Models;

namespace MiCholo.Web.Controllers
{
    public class ClienteController : ControladorBase
    {
        private readonly CatalogoService _servicio;
        public ClienteController(CatalogoService servicio) { _servicio = servicio; }

        public async Task<IActionResult> Crear(int id = 0)
        {
            return View(new Mantenedor<Cliente> { Lista = await _servicio.ListarClientesAsync(), Actual = (id > 0 ? await _servicio.ObtenerClienteAsync(id) : null) ?? new Cliente() });
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(Cliente objeto)
        {
            var r = await _servicio.GuardarClienteAsync(objeto);
            if (r.Exito) return Redirigir("Crear", r.Mensaje, true);
            ViewBag.Error = r.Mensaje;
            return View("Crear", new Mantenedor<Cliente> { Lista = await _servicio.ListarClientesAsync(), Actual = objeto });
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var r = await _servicio.DesactivarClienteAsync(id);
            return Redirigir("Crear", r.Mensaje, r.Exito);
        }
    }
}
