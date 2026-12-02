using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Negocio;
using MiCholo.Web.Models;

namespace MiCholo.Web.Controllers
{
    public class VentaController : ControladorBase
    {
        private readonly VentaService _ventas;
        private readonly InventarioService _inventario;
        private readonly CatalogoService _catalogo;
        private readonly NegocioOpciones _opciones;

        public VentaController(VentaService ventas, InventarioService inventario, CatalogoService catalogo, NegocioOpciones opciones)
        {
            _ventas = ventas;
            _inventario = inventario;
            _catalogo = catalogo;
            _opciones = opciones;
        }

        public async Task<IActionResult> Crear()
        {
            // el vendedor siempre vende desde su tienda
            var productos = await _inventario.ProductosVendiblesAsync(IdTienda);
            var clientes = (await _catalogo.ListarClientesAsync()).FindAll(c => c.Activo);
            return View(new VentaPantalla
            {
                Productos = productos, Clientes = clientes, Tienda = User.FindFirst("micholo/nombretienda")?.Value,
                TasaIgv = _opciones.TasaIgv, MontoBoletaIdentificada = _opciones.MontoBoletaIdentificada
            });
        }

        /// <summary>RF-06: recibe producto y cantidad; el servidor calcula precios, IGV y stock.</summary>
        [HttpPost]
        public async Task<IActionResult> Guardar([FromBody] VentaSolicitud venta)
        {
            var r = await _ventas.RegistrarAsync(venta, IdUsuario, IdTienda);
            return Json(new { exito = r.Exito, mensaje = r.Mensaje, id = r.Id, alertas = r.Alertas });
        }

        public async Task<IActionResult> Consultar(DateTime? inicio, DateTime? fin, string codigo, string documento, string nombres)
        {
            var modelo = new ConsultaVentas
            {
                Inicio = Fecha(inicio, DateTime.Today.AddDays(-7)), Fin = Fecha(fin, DateTime.Today),
                Codigo = codigo, Documento = documento, Nombres = nombres
            };
            modelo.Lista = await _ventas.ListarAsync(modelo.Inicio, modelo.Fin, EsAdministrador ? 0 : IdTienda, codigo, documento, nombres);
            return View(modelo);
        }

        /// <summary>RF-08: comprobante imprimible.</summary>
        public async Task<IActionResult> Documento(int id = 0)
        {
            var venta = await _ventas.ObtenerDetalleAsync(id);
            if (venta == null) return NotFound();
            if (!EsAdministrador && venta.IdTienda != IdTienda) return Forbid();
            return View(venta);
        }
    }
}
