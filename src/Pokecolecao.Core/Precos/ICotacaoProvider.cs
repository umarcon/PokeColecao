using System;
using System.Collections.Generic;
using System.Text;

using PokeColecao.Core.Cartas;

namespace PokeColecao.Core.Precos
{
    public interface ICotacaoProvider
    {
        Task<decimal?> ObterCotacaoEmReaisAsync(string moeda, CancellationToken cancellationToken = default);
    }
}
