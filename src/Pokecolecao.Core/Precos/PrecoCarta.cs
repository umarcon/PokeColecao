using System;
using System.Collections.Generic;
using System.Text;

namespace PokeColecao.Core.Precos
{
    public record PrecoCarta(decimal Valor, string Moeda, string Fonte, DateTimeOffset ObtidoEm);
}
