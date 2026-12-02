using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MiCholo.Web.Seguridad
{
    /// <summary>
    /// RF-17: ademas de iniciar sesion, el rol debe tener permiso sobre el controlador pedido.
    /// Los permisos viajan en la cookie de sesion como claims "Controlador" (tabla PERMISO).
    /// </summary>
    public class PermisoControladorFilter : IAsyncAuthorizationFilter
    {
        // Disponibles para cualquier usuario autenticado
        private static readonly string[] Libres = { "Home", "Login" };

        public Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (context.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any()) return Task.CompletedTask;
            if (context.HttpContext.User.Identity == null || !context.HttpContext.User.Identity.IsAuthenticated) return Task.CompletedTask; // lo resuelve AuthorizeFilter

            string controlador = Convert.ToString(context.RouteData.Values["controller"]);
            if (Libres.Contains(controlador, StringComparer.OrdinalIgnoreCase)) return Task.CompletedTask;
            if (context.HttpContext.User.HasClaim(c => c.Type == UsuarioClaims.Controlador && string.Equals(c.Value, controlador, StringComparison.OrdinalIgnoreCase)))
                return Task.CompletedTask;

            bool ajax = context.HttpContext.Request.Headers.ContainsKey("RequestVerificationToken")
                        && context.HttpContext.Request.ContentType != null && context.HttpContext.Request.ContentType.Contains("json");
            context.Result = ajax ? new StatusCodeResult(403) : (IActionResult)new ForbidResult();
            return Task.CompletedTask;
        }
    }
}
