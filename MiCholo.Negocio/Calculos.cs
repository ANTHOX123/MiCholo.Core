using System;

namespace MiCholo.Negocio
{
    public static class Calculos
    {
        /// <summary>
        /// El precio de venta incluye IGV (RF-07): Subtotal = Total / (1 + tasa) e Igv = Total - Subtotal.
        /// Ejemplo con 18 %: total 118.00 -> subtotal 100.00, IGV 18.00.
        /// </summary>
        public static void SepararIgv(decimal total, decimal tasa, out decimal subtotal, out decimal igv)
        {
            subtotal = Math.Round(total / (1m + tasa), 2, MidpointRounding.AwayFromZero);
            igv = total - subtotal;
        }

        public static string Texto(decimal valor)
        {
            return valor.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("es-PE"));
        }
    }
}
