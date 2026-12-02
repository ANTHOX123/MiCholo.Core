using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Entidades;
using MiCholo.Negocio;
using MiCholo.Web.Models;

namespace MiCholo.Web.Controllers
{
    public class ProductoController : ControladorBase
    {
        private readonly CatalogoService _catalogo;
        private readonly InventarioService _inventario;

        public ProductoController(CatalogoService catalogo, InventarioService inventario)
        {
            _catalogo = catalogo;
            _inventario = inventario;
        }

        private async Task<ProductoPantalla> Pantalla(Producto actual)
        {
            return new ProductoPantalla
            {
                Lista = await _catalogo.ListarProductosAsync(),
                Actual = actual,
                Categorias = (await _catalogo.ListarCategoriasAsync()).Where(c => c.Activo).ToList()
            };
        }

        public async Task<IActionResult> Crear(int id = 0)
        {
            return View(await Pantalla((id > 0 ? await _catalogo.ObtenerProductoAsync(id) : null) ?? new Producto()));
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(Producto objeto)
        {
            var r = await _catalogo.GuardarProductoAsync(objeto);
            if (r.Exito) return Redirigir("Crear", r.Mensaje, true);
            ViewBag.Error = r.Mensaje;
            return View("Crear", await Pantalla(objeto));
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var r = await _catalogo.DesactivarProductoAsync(id);
            return Redirigir("Crear", r.Mensaje, r.Exito);
        }

        // ---------- Asignar producto a tienda ----------
        private async Task<AsignarPantalla> PantallaAsignar(AsignacionFormulario actual)
        {
            return new AsignarPantalla
            {
                Asignaciones = await _inventario.ConsultarStockAsync(0, false, ""),
                Actual = actual,
                Productos = (await _catalogo.ListarProductosAsync()).Where(p => p.Activo).ToList(),
                Tiendas = (await _catalogo.ListarTiendasAsync()).Where(t => t.Activo).ToList()
            };
        }

        public async Task<IActionResult> Asignar()
        {
            return View(await PantallaAsignar(new AsignacionFormulario()));
        }

        [HttpPost]
        public async Task<IActionResult> GuardarAsignacion(AsignacionFormulario objeto)
        {
            var r = await _inventario.GuardarAsignacionAsync(objeto);
            if (r.Exito) return Redirigir("Asignar", r.Mensaje, true);
            ViewBag.Error = r.Mensaje;
            return View("Asignar", await PantallaAsignar(objeto));
        }

        [HttpPost]
        public async Task<IActionResult> QuitarAsignacion(int id)
        {
            var r = await _inventario.QuitarAsignacionAsync(id);
            return Redirigir("Asignar", r.Mensaje, r.Exito);
        }
    }
}
