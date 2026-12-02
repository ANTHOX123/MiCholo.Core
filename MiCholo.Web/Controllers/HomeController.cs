using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Negocio;
using MiCholo.Web.Models;

namespace MiCholo.Web.Controllers
{
    public class HomeController : ControladorBase
    {
        private readonly InventarioService _inventario;
        private readonly VentaService _ventas;
        private readonly CatalogoService _catalogo;

        public HomeController(InventarioService inventario, VentaService ventas, CatalogoService catalogo)
        {
            _inventario = inventario;
            _ventas = ventas;
            _catalogo = catalogo;
        }

        public async Task<IActionResult> Index()
        {
            int tienda = EsAdministrador ? 0 : IdTienda;
            var hoy = await _ventas.ListarAsync(DateTime.Today, DateTime.Today, tienda, null, null, null);
            var stock = await _inventario.ConsultarStockAsync(tienda, true, "");
            var modelo = new Tablero
            {
                Nombre = User.Identity.Name,
                Rol = User.Claims.Where(c => c.Type == System.Security.Claims.ClaimTypes.Role).Select(c => c.Value).FirstOrDefault(),
                VentasHoy = hoy.Count,
                TotalHoy = hoy.Sum(v => v.Total),
                Alertas = stock.Count,
                Productos = (await _inventario.ConsultarStockAsync(tienda, false, "")).Count,
                StockBajo = stock.Take(6).ToList()
            };
            return View(modelo);
        }

        /// <summary>Cantidad de alertas para la insignia del menu (RF-12).</summary>
        [HttpGet]
        public async Task<IActionResult> AlertasStock()
        {
            int cantidad = await _inventario.ContarAlertasAsync(EsAdministrador ? 0 : IdTienda);
            return Json(new { cantidad });
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
