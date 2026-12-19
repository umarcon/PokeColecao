using System;
using System.Collections.Generic;
using System.Text;

using PokeColecao.Core.Precos;

namespace PokeColecao.Core.Expansoes
{
    public interface IExpansaoProvider
    {
        Task<IReadOnlyList<Expansao>> ObterExpansoesAsync(CancellationToken cancellationToken = default);
    }
}
