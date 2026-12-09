using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace SistemaTesis.Services
{
    /// <summary>
    /// Arma / desarma el número de resolución a partir de solo el número, el tipo y la fecha.
    ///   Tipo 1 (Directoral): 101-2019-EPInf
    ///   Tipo 2 (Decanato):   009-2023/FCFYM-Dec
    /// </summary>
    public static class NumeroResolucionHelper
    {
        private static readonly Regex FormatoCompleto =
            new Regex(@"^(\d+)-(\d{4})(?:/FCFYM-Dec|-EPInf)$", RegexOptions.Compiled);

        /// <summary>
        /// Si "numero" son solo dígitos, devuelve el número completo; si el usuario escribió
        /// algo distinto (ej. la resolución ya completa) se respeta tal cual.
        /// </summary>
        public static string Componer(string? numero, int idTipoResolucion, DateTime fechaEmision)
        {
            string valor = (numero ?? string.Empty).Trim();

            if (valor.Length == 0 || !valor.All(char.IsAsciiDigit) || !int.TryParse(valor, out int n))
                return valor;

            string num = n.ToString("D3");

            return idTipoResolucion switch
            {
                1 => $"{num}-{fechaEmision.Year}-EPInf",
                2 => $"{num}-{fechaEmision.Year}/FCFYM-Dec",
                _ => valor
            };
        }

        /// <summary>
        /// Operación inversa (para la pantalla de edición): devuelve solo el número si el valor guardado
        /// coincide exactamente con lo que se generaría con ese tipo y fecha; si no, lo deja intacto.
        /// </summary>
        public static string ExtraerNumero(string? completo, int idTipoResolucion, DateTime? fechaEmision)
        {
            string valor = (completo ?? string.Empty).Trim();
            var m = FormatoCompleto.Match(valor);

            if (!m.Success || !fechaEmision.HasValue) return valor;

            string numero = m.Groups[1].Value;
            return Componer(numero, idTipoResolucion, fechaEmision.Value) == valor ? numero : valor;
        }
    }
}
