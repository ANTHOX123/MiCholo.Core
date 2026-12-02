using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiCholo.Negocio;
using MiCholo.Web.Seguridad;

namespace MiCholo.Web.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        private readonly AutenticacionService _auth;

        public LoginController(AutenticacionService auth) { _auth = auth; }

        [HttpGet]
        public IActionResult Index()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string correo, string clave)
        {
            var (sesion, mensaje) = await _auth.AutenticarAsync(correo, clave);
            if (sesion == null)
            {
                ViewBag.Error = mensaje;
                return View();
            }
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, UsuarioClaims.Crear(sesion, CookieAuthenticationDefaults.AuthenticationScheme));
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Salir()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index");
        }

        [Authorize]
        public IActionResult AccesoDenegado()
        {
            Response.StatusCode = 403;
            return View();
        }
    }
}
