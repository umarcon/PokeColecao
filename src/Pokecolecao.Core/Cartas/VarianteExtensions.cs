using System;
using System.Collections.Generic;
using System.Text;

namespace PokeColecao.Core.Cartas
{
    public static class VarianteExtensions
    {
        public static bool EhUnica(this Variante variante)
        {
            int valor = (int)variante;
            return valor != 0 && (valor & (valor - 1)) == 0;
        }
    }
}
