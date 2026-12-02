using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Negocio;
using MiCholo.Web.Models;

namespace MiCholo.Web.Controllers
{
    public class CompraController : ControladorBase
    {
        private readonly CompraService _compras;
        private readonly CatalogoService _catalogo;
        private readonly InventarioService _inventario;

        public CompraController(CompraService compras, CatalogoService catalogo, InventarioService inventario)
        {
            _compras = compras;
            _catalogo = catalogo;
            _inventario = inventario;
        }

        public async Task<IActionResult> Crear()
        {
            return View(new CompraPantalla
            {
                Proveedores = (await _catalogo.ListarProveedoresAsync()).Where(p => p.Activo).ToList(),
                Tiendas = (await _catalogo.ListarTiendasAsync()).Where(t => t.Activo).ToList(),
                Asignaciones = await _inventario.ConsultarStockAsync(0, false, "")
            });
        }

        [HttpPost]
        public async Task<IActionResult> Guardar([FromBody] CompraSolicitud compra)
        {
            var r = await _compras.RegistrarAsync(compra, IdUsuario);
            return Json(new { exito = r.Exito, mensaje = r.Mensaje, id = r.Id });
        }

        public async Task<IActionResult> Consultar(DateTime? inicio, DateTime? fin, int idProveedor = 0, int idTienda = 0)
        {
            var modelo = new ConsultaCompras
            {
                Inicio = Fecha(inicio, DateTime.Today.AddDays(-30)), Fin = Fecha(fin, DateTime.Today),
                IdProveedor = idProveedor, IdTienda = idTienda,
                Proveedores = await _catalogo.ListarProveedoresAsync(), Tiendas = await _catalogo.ListarTiendasAsync()
            };
            modelo.Lista = await _compras.ListarAsync(modelo.Inicio, modelo.Fin, idProveedor, idTienda);
            return View(modelo);
        }

        public async Task<IActionResult> Documento(int id = 0)
        {
            var compra = await _compras.ObtenerDetalleAsync(id);
            if (compra == null) return NotFound();
            return View(compra);
        }
    }
}
