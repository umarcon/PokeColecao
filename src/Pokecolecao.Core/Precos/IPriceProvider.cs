using System;
using System.Collections.Generic;
using System.Text;

using PokeColecao.Core.Cartas;

namespace PokeColecao.Core.Precos
{
    public interface IPriceProvider
    {
        Task<PrecoCarta?> ObterPrecoAsync(string idCarta, Variante variante, CancellationToken cancellationToken = default);
    }
}
