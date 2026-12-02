using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MiCholo.Datos;
using MiCholo.Entidades;

namespace MiCholo.Negocio
{
    /// <summary>RF-16: usuarios, roles y permisos.</summary>
    public class UsuarioService
    {
        private readonly MiCholoContext _db;

        public UsuarioService(MiCholoContext db) { _db = db; }

        // ---------- Usuarios ----------
        public async Task<List<UsuarioListado>> ListarUsuariosAsync()
        {
            return await _db.Usuarios.AsNoTracking()
                .OrderBy(u => u.Apellidos).ThenBy(u => u.Nombres)
                .Select(u => new UsuarioListado
                {
                    IdUsuario = u.IdUsuario, Nombres = u.Nombres, Apellidos = u.Apellidos, Correo = u.Correo,
                    IdTienda = u.IdTienda, Tienda = u.Tienda.Nombre, IdRol = u.IdRol, Rol = u.Rol.Descripcion, Activo = u.Activo
                }).ToListAsync();
        }

        public async Task<UsuarioFormulario> ObtenerFormularioAsync(int id)
        {
            return await _db.Usuarios.AsNoTracking().Where(u => u.IdUsuario == id)
                .Select(u => new UsuarioFormulario
                {
                    IdUsuario = u.IdUsuario, Nombres = u.Nombres, Apellidos = u.Apellidos, Correo = u.Correo,
                    IdTienda = u.IdTienda, IdRol = u.IdRol, Activo = u.Activo
                }).FirstOrDefaultAsync();
        }

        public async Task<Resultado> GuardarUsuarioAsync(UsuarioFormulario f)
        {
            if (f == null) return Resultado.Error("Datos no validos.");
            f.Nombres = (f.Nombres ?? "").Trim();
            f.Apellidos = (f.Apellidos ?? "").Trim();
            f.Correo = (f.Correo ?? "").Trim();
            if (f.Nombres.Length == 0 || f.Apellidos.Length == 0) return Resultado.Error("Ingrese nombres y apellidos.");
            if (!Regex.IsMatch(f.Correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) return Resultado.Error("Correo no valido.");
            if (f.IdRol <= 0 || f.IdTienda <= 0) return Resultado.Error("Seleccione rol y tienda.");
            if (!await _db.Roles.AnyAsync(r => r.IdRol == f.IdRol && r.Activo)) return Resultado.Error("El rol no existe o esta inactivo.");
            if (!await _db.Tiendas.AnyAsync(t => t.IdTienda == f.IdTienda && t.Activo)) return Resultado.Error("La tienda no existe o esta inactiva.");
            if (await _db.Usuarios.AnyAsync(u => u.Correo == f.Correo && u.IdUsuario != f.IdUsuario))
                return Resultado.Error("Ya existe un usuario con ese correo.");

            Usuario u;
            if (f.IdUsuario == 0)
            {
                string error = Seguridad.ValidarClaveNueva(f.Clave);
                if (error != null) return Resultado.Error(error);
                u = new Usuario { ClaveHash = Seguridad.HashClave(f.Clave) };
                _db.Usuarios.Add(u);
            }
            else
            {
                u = await _db.Usuarios.FirstOrDefaultAsync(x => x.IdUsuario == f.IdUsuario);
                if (u == null) return Resultado.Error("El usuario no existe.");
                if (!string.IsNullOrEmpty(f.Clave))
                {
                    string error = Seguridad.ValidarClaveNueva(f.Clave);
                    if (error != null) return Resultado.Error(error);
                    u.ClaveHash = Seguridad.HashClave(f.Clave);
                }
            }
            u.Nombres = f.Nombres; u.Apellidos = f.Apellidos; u.Correo = f.Correo;
            u.IdRol = f.IdRol; u.IdTienda = f.IdTienda; u.Activo = f.Activo;
            await _db.SaveChangesAsync();
            return Resultado.Ok("Usuario guardado.", u.IdUsuario);
        }

        /// <summary>Baja logica. Nadie puede dar de baja su propio usuario.</summary>
        public async Task<Resultado> DesactivarUsuarioAsync(int id, int idUsuarioActual)
        {
            if (id == idUsuarioActual) return Resultado.Error("No puede eliminar su propio usuario.");
            var u = await _db.Usuarios.FirstOrDefaultAsync(x => x.IdUsuario == id);
            if (u == null) return Resultado.Error("El usuario no existe.");
            u.Activo = false;
            await _db.SaveChangesAsync();
            return Resultado.Ok("Usuario desactivado.");
        }

        // ---------- Roles ----------
        public Task<List<Rol>> ListarRolesAsync()
        {
            return _db.Roles.AsNoTracking().OrderBy(r => r.Descripcion).ToListAsync();
        }

        public Task<Rol> ObtenerRolAsync(int id)
        {
            return _db.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.IdRol == id);
        }

        public async Task<Resultado> GuardarRolAsync(Rol r)
        {
            string descripcion = (r == null ? "" : r.Descripcion ?? "").Trim().ToUpperInvariant();
            if (descripcion.Length == 0) return Resultado.Error("Ingrese el nombre del rol.");
            if (await _db.Roles.AnyAsync(x => x.Descripcion == descripcion && x.IdRol != r.IdRol))
                return Resultado.Error("Ya existe un rol con ese nombre.");

            Rol rol;
            if (r.IdRol == 0)
            {
                rol = new Rol();
                _db.Roles.Add(rol);
            }
            else
            {
                rol = await _db.Roles.FirstOrDefaultAsync(x => x.IdRol == r.IdRol);
                if (rol == null) return Resultado.Error("El rol no existe.");
                if (!r.Activo && await _db.Usuarios.AnyAsync(u => u.IdRol == rol.IdRol && u.Activo))
                    return Resultado.Error("No se puede desactivar un rol que tiene usuarios activos.");
            }
            rol.Descripcion = descripcion;
            rol.Activo = r.IdRol == 0 ? true : r.Activo;
            await _db.SaveChangesAsync();

            if (r.IdRol == 0)
            {
                // un rol nuevo nace con todos los permisos desactivados
                foreach (int idSub in await _db.SubMenus.Select(s => s.IdSubMenu).ToListAsync())
                    _db.Permisos.Add(new Permiso { IdRol = rol.IdRol, IdSubMenu = idSub, Activo = false });
                await _db.SaveChangesAsync();
            }
            return Resultado.Ok("Rol guardado.", rol.IdRol);
        }

        // ---------- Permisos ----------
        public async Task<List<Permiso>> ListarPermisosAsync(int idRol)
        {
            var existentes = await _db.Permisos.Include(p => p.SubMenu).ThenInclude(s => s.Menu)
                .Where(p => p.IdRol == idRol).ToListAsync();
            // si se agrego una opcion de menu despues de crear el rol, aparece desactivada
            var faltantes = await _db.SubMenus.Include(s => s.Menu)
                .Where(s => !_db.Permisos.Any(p => p.IdRol == idRol && p.IdSubMenu == s.IdSubMenu)).ToListAsync();
            foreach (var s in faltantes)
                existentes.Add(new Permiso { IdRol = idRol, IdSubMenu = s.IdSubMenu, Activo = false, SubMenu = s });
            return existentes.OrderBy(p => p.SubMenu.IdMenu).ThenBy(p => p.SubMenu.IdSubMenu).ToList();
        }

        public async Task<Resultado> GuardarPermisosAsync(int idRol, IEnumerable<int> idSubMenusActivos)
        {
            var rol = await _db.Roles.FirstOrDefaultAsync(r => r.IdRol == idRol);
            if (rol == null) return Resultado.Error("El rol no existe.");
            var activos = new HashSet<int>(idSubMenusActivos ?? new int[0]);

            // el administrador conserva siempre Roles y Permisos para no quedar sin acceso a la administracion
            if (rol.Descripcion == "ADMINISTRADOR")
            {
                var criticos = await _db.SubMenus.Where(s => s.Controlador == "Rol" || s.Controlador == "Permisos").Select(s => s.IdSubMenu).ToListAsync();
                foreach (int c in criticos) activos.Add(c);
            }

            var filas = await _db.Permisos.Where(p => p.IdRol == idRol).ToListAsync();
            foreach (int idSub in await _db.SubMenus.Select(s => s.IdSubMenu).ToListAsync())
            {
                var fila = filas.FirstOrDefault(p => p.IdSubMenu == idSub);
                if (fila == null) _db.Permisos.Add(new Permiso { IdRol = idRol, IdSubMenu = idSub, Activo = activos.Contains(idSub) });
                else fila.Activo = activos.Contains(idSub);
            }
            await _db.SaveChangesAsync();
            return Resultado.Ok("Permisos actualizados.");
        }
    }
}
