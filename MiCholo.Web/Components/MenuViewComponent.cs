using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Negocio;
using MiCholo.Web.Seguridad;

namespace MiCholo.Web.Components
{
    /// <summary>Menu superior: solo muestra las opciones que el rol tiene activas (RF-17).</summary>
    public class MenuViewComponent : ViewComponent
    {
        private readonly AutenticacionService _auth;
        public MenuViewComponent(AutenticacionService auth) { _auth = auth; }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            int idRol;
            if (!int.TryParse(UserClaimsPrincipal.FindFirstValue(UsuarioClaims.IdRol), out idRol)) return Content("");
            var opciones = await _auth.MenuAsync(idRol);
            return View(opciones.GroupBy(o => o.Menu).ToList());
        }
    }
}
