using System;
using System.Collections.Generic;

namespace MiCholo.Entidades
{
    /// <summary>Perfil del usuario. Define que modulos puede usar (RF-16, RF-17).</summary>
    public class Rol
    {
        public int IdRol { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
        public ICollection<Permiso> Permisos { get; set; } = new List<Permiso>();
    }

    public class Tienda
    {
        public int IdTienda { get; set; }
        public string Nombre { get; set; }
        public string Ruc { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public bool Activo { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }

    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Correo { get; set; }
        /// <summary>Hash PBKDF2 con sal (RNF-05). Nunca se guarda la clave en texto.</summary>
        public string ClaveHash { get; set; }
        public int IdTienda { get; set; }
        public int IdRol { get; set; }
        public bool Activo { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public Tienda Tienda { get; set; }
        public Rol Rol { get; set; }
    }

    public class Menu
    {
        public int IdMenu { get; set; }
        public string Nombre { get; set; }
        public string Icono { get; set; }
        public bool Activo { get; set; } = true;

        public ICollection<SubMenu> SubMenus { get; set; } = new List<SubMenu>();
    }

    /// <summary>Opcion de menu. "Controlador" es el controlador MVC que protege el permiso.</summary>
    public class SubMenu
    {
        public int IdSubMenu { get; set; }
        public int IdMenu { get; set; }
        public string Nombre { get; set; }
        public string Controlador { get; set; }
        public string Vista { get; set; }
        public string Icono { get; set; }
        public bool Activo { get; set; } = true;

        public Menu Menu { get; set; }
    }

    /// <summary>Relacion muchos a muchos Rol - SubMenu con estado.</summary>
    public class Permiso
    {
        public int IdPermiso { get; set; }
        public int IdRol { get; set; }
        public int IdSubMenu { get; set; }
        public bool Activo { get; set; } = true;

        public Rol Rol { get; set; }
        public SubMenu SubMenu { get; set; }
    }
}
