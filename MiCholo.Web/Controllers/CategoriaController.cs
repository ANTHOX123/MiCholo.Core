using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Entidades;
using MiCholo.Negocio;
using MiCholo.Web.Models;

namespace MiCholo.Web.Controllers
{
    public class CategoriaController : ControladorBase
    {
        private readonly CatalogoService _servicio;
        public CategoriaController(CatalogoService servicio) { _servicio = servicio; }

        public async Task<IActionResult> Crear(int id = 0)
        {
            return View(new Mantenedor<Categoria> { Lista = await _servicio.ListarCategoriasAsync(), Actual = (id > 0 ? await _servicio.ObtenerCategoriaAsync(id) : null) ?? new Categoria() });
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(Categoria objeto)
        {
            var r = await _servicio.GuardarCategoriaAsync(objeto);
            if (r.Exito) return Redirigir("Crear", r.Mensaje, true);
            ViewBag.Error = r.Mensaje;
            return View("Crear", new Mantenedor<Categoria> { Lista = await _servicio.ListarCategoriasAsync(), Actual = objeto });
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var r = await _servicio.DesactivarCategoriaAsync(id);
            return Redirigir("Crear", r.Mensaje, r.Exito);
        }
    }
}
