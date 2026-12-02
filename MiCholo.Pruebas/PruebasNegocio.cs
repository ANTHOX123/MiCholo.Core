using System;
using MiCholo.Negocio;
using Xunit;

namespace MiCholo.Pruebas
{
    /// <summary>CP-01..CP-08 de docs/Trazabilidad.md: reglas de negocio que no necesitan base de datos.</summary>
    public class PruebasSeguridad
    {
        [Fact]
        public void Hash_y_verificacion_correctos()
        {
            string h = Seguridad.HashClave("Admin#2026");
            Assert.StartsWith("PBKDF2$", h);
            Assert.True(Seguridad.VerificarClave("Admin#2026", h));
            Assert.False(Seguridad.VerificarClave("otra", h));
        }

        [Fact]
        public void Misma_clave_genera_hashes_distintos_por_la_sal()
        {
            Assert.NotEqual(Seguridad.HashClave("Abcdef12"), Seguridad.HashClave("Abcdef12"));
        }

        [Fact]
        public void Hash_corrupto_o_vacio_no_verifica()
        {
            Assert.False(Seguridad.VerificarClave("x", "texto-sin-formato"));
            Assert.False(Seguridad.VerificarClave("x", "PBKDF2$100$@@@$@@@"));
            Assert.False(Seguridad.VerificarClave("", Seguridad.HashClave("Abcdef12")));
        }

        [Theory]
        [InlineData("Ab1", false)]
        [InlineData("abcdefg1", false)]
        [InlineData("ABCDEFG1", false)]
        [InlineData("Abcdefgh", false)]
        [InlineData("Abcdef12", true)]
        public void Politica_de_claves(string clave, bool valida)
        {
            Assert.Equal(valida, Seguridad.ValidarClaveNueva(clave) == null);
        }
    }

    public class PruebasBloqueo
    {
        [Fact]
        public void Bloquea_al_quinto_fallo_y_libera_con_el_tiempo()
        {
            DateTime ahora = new DateTime(2026, 1, 1, 10, 0, 0);
            var control = new ControlIntentos(5, 10, () => ahora);
            int min;
            for (int i = 0; i < 4; i++) control.RegistrarFallo("a@b.com");
            Assert.False(control.EstaBloqueado("a@b.com", out min));
            control.RegistrarFallo("a@b.com");
            Assert.True(control.EstaBloqueado("A@B.com ", out min));
            Assert.Equal(10, min);
            ahora = ahora.AddMinutes(11);
            Assert.False(control.EstaBloqueado("a@b.com", out min));
        }

        [Fact]
        public void Limpiar_reinicia_el_conteo()
        {
            var control = new ControlIntentos(2, 10);
            int min;
            control.RegistrarFallo("x@y.com");
            control.Limpiar("x@y.com");
            control.RegistrarFallo("x@y.com");
            Assert.False(control.EstaBloqueado("x@y.com", out min));
        }
    }

    public class PruebasIgv
    {
        [Theory]
        [InlineData(118.00, 100.00, 18.00)]
        [InlineData(50.00, 42.37, 7.63)]
        [InlineData(0.00, 0.00, 0.00)]
        public void Separa_igv_incluido_al_18(double total, double subtotalEsperado, double igvEsperado)
        {
            decimal s, i;
            Calculos.SepararIgv((decimal)total, 0.18m, out s, out i);
            Assert.Equal((decimal)subtotalEsperado, s);
            Assert.Equal((decimal)igvEsperado, i);
            Assert.Equal((decimal)total, s + i);
        }
    }

    public class PruebasAjustes
    {
        private static AjusteSolicitud Solicitud(string tipo, int cantidad, bool incrementa = false, string detalle = "motivo")
        {
            return new AjusteSolicitud { IdProducto = 1, IdTienda = 1, TipoAjuste = tipo, Cantidad = cantidad, Incrementa = incrementa, Detalle = detalle };
        }

        [Fact]
        public void Variacion_segun_tipo()
        {
            Assert.Equal(-3, InventarioService.CalcularVariacion(Solicitud("MERMA", 3)));
            Assert.Equal(3, InventarioService.CalcularVariacion(Solicitud("DEVOLUCION", 3)));
            Assert.Equal(4, InventarioService.CalcularVariacion(Solicitud("CORRECCION", 4, true)));
            Assert.Equal(-4, InventarioService.CalcularVariacion(Solicitud("CORRECCION", 4, false)));
        }

        [Fact]
        public void Validaciones_del_ajuste()
        {
            Assert.Null(InventarioService.ValidarAjuste(Solicitud("MERMA", 1)));
            Assert.NotNull(InventarioService.ValidarAjuste(Solicitud("MERMA", 0)));
            Assert.NotNull(InventarioService.ValidarAjuste(Solicitud("MERMA", 1, false, "  ")));
            Assert.NotNull(InventarioService.ValidarAjuste(Solicitud("ROBO", 1)));
            Assert.NotNull(InventarioService.ValidarAjuste(null));
        }
    }
}
