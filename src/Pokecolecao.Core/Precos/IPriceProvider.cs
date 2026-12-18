using System;
using System.Collections.Generic;
using System.Text;

namespace PokeColecao.Core.Precos
{
    public interface IPriceProvider
    {
        Task<PrecoCarta?> ObterPrecoAsync(string idCarta, CancellationToken cancellationToken = default);
    }
}
