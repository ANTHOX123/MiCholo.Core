using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace MiCholo.Negocio
{
    /// <summary>Proteccion de contrasenas (RNF-05): PBKDF2-SHA256 con sal aleatoria por usuario.</summary>
    public static class Seguridad
    {
        private const int Iteraciones = 100000;
        private const int BytesSal = 16;
        private const int BytesHash = 32;

        /// <summary>Formato guardado: PBKDF2$iteraciones$sal$hash (Base64).</summary>
        public static string HashClave(string clave)
        {
            if (string.IsNullOrEmpty(clave)) throw new ArgumentException("La clave no puede estar vacia.");
            byte[] sal = RandomNumberGenerator.GetBytes(BytesSal);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(clave, sal, Iteraciones, HashAlgorithmName.SHA256, BytesHash);
            return "PBKDF2$" + Iteraciones + "$" + Convert.ToBase64String(sal) + "$" + Convert.ToBase64String(hash);
        }

        public static bool VerificarClave(string clave, string guardado)
        {
            if (string.IsNullOrEmpty(clave) || string.IsNullOrEmpty(guardado)) return false;
            string[] partes = guardado.Split('$');
            if (partes.Length != 4 || partes[0] != "PBKDF2") return false;
            int iteraciones;
            if (!int.TryParse(partes[1], out iteraciones) || iteraciones <= 0) return false;
            try
            {
                byte[] sal = Convert.FromBase64String(partes[2]);
                byte[] esperado = Convert.FromBase64String(partes[3]);
                byte[] calculado = Rfc2898DeriveBytes.Pbkdf2(clave, sal, iteraciones, HashAlgorithmName.SHA256, esperado.Length);
                return CryptographicOperations.FixedTimeEquals(calculado, esperado); // tiempo constante
            }
            catch (FormatException)
            {
                return false;
            }
        }

        /// <summary>Politica de claves nuevas: minimo 8 caracteres, con mayuscula, minuscula y numero.</summary>
        public static string ValidarClaveNueva(string clave)
        {
            if (string.IsNullOrEmpty(clave) || clave.Length < 8) return "La clave debe tener al menos 8 caracteres.";
            if (!Regex.IsMatch(clave, "[A-Z]")) return "La clave debe incluir una mayuscula.";
            if (!Regex.IsMatch(clave, "[a-z]")) return "La clave debe incluir una minuscula.";
            if (!Regex.IsMatch(clave, "[0-9]")) return "La clave debe incluir un numero.";
            return null;
        }
    }

    /// <summary>Bloqueo temporal por intentos fallidos de inicio de sesion (CP-02).</summary>
    public class ControlIntentos
    {
        private readonly int _maximo;
        private readonly TimeSpan _bloqueo;
        private readonly Func<DateTime> _ahora;
        private readonly Dictionary<string, Registro> _registros = new Dictionary<string, Registro>();
        private readonly object _candado = new object();

        private class Registro { public int Fallos; public DateTime? BloqueadoHasta; }

        public ControlIntentos(int maximo = 5, int minutosBloqueo = 10, Func<DateTime> ahora = null)
        {
            _maximo = maximo;
            _bloqueo = TimeSpan.FromMinutes(minutosBloqueo);
            _ahora = ahora ?? (() => DateTime.Now);
        }

        public bool EstaBloqueado(string correo, out int minutosRestantes)
        {
            minutosRestantes = 0;
            lock (_candado)
            {
                Registro r;
                if (!_registros.TryGetValue(Clave(correo), out r) || r.BloqueadoHasta == null) return false;
                if (r.BloqueadoHasta.Value <= _ahora())
                {
                    _registros.Remove(Clave(correo));
                    return false;
                }
                minutosRestantes = (int)Math.Ceiling((r.BloqueadoHasta.Value - _ahora()).TotalMinutes);
                return true;
            }
        }

        public void RegistrarFallo(string correo)
        {
            lock (_candado)
            {
                Registro r;
                if (!_registros.TryGetValue(Clave(correo), out r)) { r = new Registro(); _registros[Clave(correo)] = r; }
                r.Fallos++;
                if (r.Fallos >= _maximo) r.BloqueadoHasta = _ahora().Add(_bloqueo);
            }
        }

        public void Limpiar(string correo)
        {
            lock (_candado) { _registros.Remove(Clave(correo)); }
        }

        private static string Clave(string correo)
        {
            return (correo ?? "").Trim().ToLowerInvariant();
        }
    }
}
