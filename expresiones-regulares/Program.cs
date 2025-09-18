using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace expresiones_regulares
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string frase = "Mi nombre es Juan y mi n# de tfno es (+44)123-12-52 (+34)123-45-67 y el codigo postal es 29679";

            string frase = "Mi web es https://www.pildorasinformaticas.es";

            string patron = "https://(www.)?pildorasinformaticas.es";  //\d{3}-\d{2}-\d{2} \+34|\+44

            Regex miRegex = new Regex(patron);

            MatchCollection elMatch = miRegex.Matches(frase);

            if (elMatch.Count > 0) Console.WriteLine("Se ha encontrado una J");
            else Console.WriteLine("No se ha encontrado J");
        }
    }
}
