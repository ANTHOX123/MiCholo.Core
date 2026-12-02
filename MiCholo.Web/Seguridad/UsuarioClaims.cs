using System.Collections.Generic;
using System.Security.Claims;
using MiCholo.Negocio;

namespace MiCholo.Web.Seguridad
{
    public static class UsuarioClaims
    {
        public const string Controlador = "micholo/controlador";
        public const string IdTienda = "micholo/tienda";
        public const string Tienda = "micholo/nombretienda";
        public const string IdRol = "micholo/idrol";
        public const string Administrador = "ADMINISTRADOR";

        public static ClaimsPrincipal Crear(SesionUsuario s, string esquema)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, s.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, s.NombreCompleto),
                new Claim(ClaimTypes.Email, s.Correo),
                new Claim(ClaimTypes.Role, s.Rol),
                new Claim(IdRol, s.IdRol.ToString()),
                new Claim(IdTienda, s.IdTienda.ToString()),
                new Claim(Tienda, s.Tienda)
            };
            foreach (string c in s.Controladores) claims.Add(new Claim(Controlador, c));
            return new ClaimsPrincipal(new ClaimsIdentity(claims, esquema));
        }
    }
}
