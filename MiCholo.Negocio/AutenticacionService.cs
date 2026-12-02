using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MiCholo.Datos;

namespace MiCholo.Negocio
{
    /// <summary>RF-01 (inicio de sesion) y RF-17 (acceso por rol).</summary>
    public class AutenticacionService
    {
        public const string MensajeCredenciales = "Correo o clave incorrectos.";

        private readonly MiCholoContext _db;
        private readonly ControlIntentos _intentos;

        public AutenticacionService(MiCholoContext db, ControlIntentos intentos)
        {
            _db = db;
            _intentos = intentos;
        }

        /// <summary>Devuelve la sesion del usuario o null con el mensaje del motivo (el mismo texto para correo o clave erroneos).</summary>
        public async Task<(SesionUsuario Sesion, string Mensaje)> AutenticarAsync(string correo, string clave)
        {
            correo = (correo ?? "").Trim();
            if (correo.Length == 0 || string.IsNullOrEmpty(clave)) return (null, "Ingrese correo y clave.");

            int minutos;
            if (_intentos.EstaBloqueado(correo, out minutos))
                return (null, "Cuenta bloqueada por intentos fallidos. Intente de nuevo en " + minutos + " minuto(s).");

            var usuario = await _db.Usuarios
                .Include(u => u.Rol).Include(u => u.Tienda)
                .FirstOrDefaultAsync(u => u.Correo == correo);

            // Aunque el correo no exista se calcula un hash para que el tiempo de respuesta sea parecido
            string guardado = usuario != null ? usuario.ClaveHash : "PBKDF2$100000$AAAAAAAAAAAAAAAAAAAAAA==$AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=";
            bool claveCorrecta = Seguridad.VerificarClave(clave, guardado);

            if (usuario == null || !claveCorrecta || !usuario.Activo || !usuario.Rol.Activo)
            {
                _intentos.RegistrarFallo(correo);
                return (null, MensajeCredenciales);
            }

            _intentos.Limpiar(correo);
            var sesion = new SesionUsuario
            {
                IdUsuario = usuario.IdUsuario,
                NombreCompleto = usuario.Nombres + " " + usuario.Apellidos,
                Correo = usuario.Correo,
                IdRol = usuario.IdRol,
                Rol = usuario.Rol.Descripcion,
                IdTienda = usuario.IdTienda,
                Tienda = usuario.Tienda.Nombre,
                Controladores = await ControladoresPermitidosAsync(usuario.IdRol)
            };
            return (sesion, null);
        }

        public async Task<List<string>> ControladoresPermitidosAsync(int idRol)
        {
            return await _db.Permisos
                .Where(p => p.IdRol == idRol && p.Activo && p.SubMenu.Activo)
                .Select(p => p.SubMenu.Controlador)
                .Distinct()
                .ToListAsync();
        }

        /// <summary>Opciones del menu lateral segun el rol.</summary>
        public async Task<List<OpcionMenu>> MenuAsync(int idRol)
        {
            return await _db.Permisos
                .Where(p => p.IdRol == idRol && p.Activo && p.SubMenu.Activo && p.SubMenu.Menu.Activo)
                .OrderBy(p => p.SubMenu.IdMenu).ThenBy(p => p.SubMenu.IdSubMenu)
                .Select(p => new OpcionMenu
                {
                    Menu = p.SubMenu.Menu.Nombre,
                    IconoMenu = p.SubMenu.Menu.Icono,
                    Nombre = p.SubMenu.Nombre,
                    Controlador = p.SubMenu.Controlador,
                    Vista = p.SubMenu.Vista,
                    Icono = p.SubMenu.Icono
                })
                .ToListAsync();
        }
    }
}
