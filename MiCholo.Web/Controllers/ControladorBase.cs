using System;
using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MiCholo.Web.Seguridad;

namespace MiCholo.Web.Controllers
{
    public abstract class ControladorBase : Controller
    {
        protected int IdUsuario { get { return Entero(ClaimTypes.NameIdentifier); } }
        protected int IdTienda { get { return Entero(UsuarioClaims.IdTienda); } }
        protected int IdRol { get { return Entero(UsuarioClaims.IdRol); } }
        protected bool EsAdministrador { get { return User.IsInRole(UsuarioClaims.Administrador); } }

        private int Entero(string tipo)
        {
            int v;
            return int.TryParse(User.FindFirstValue(tipo), out v) ? v : 0;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            ViewBag.EsAdmin = EsAdministrador;
            base.OnActionExecuting(context);
        }

        /// <summary>El administrador puede elegir tienda (0 = todas); el vendedor queda limitado a la suya.</summary>
        protected int TiendaPermitida(int solicitada)
        {
            return EsAdministrador ? solicitada : IdTienda;
        }

        protected static DateTime Fecha(DateTime? valor, DateTime porDefecto)
        {
            return valor.HasValue ? valor.Value.Date : porDefecto.Date;
        }

        protected IActionResult Redirigir(string accion, string mensaje, bool exito)
        {
            TempData[exito ? "Mensaje" : "Error"] = mensaje;
            return RedirectToAction(accion);
        }
    }
}
