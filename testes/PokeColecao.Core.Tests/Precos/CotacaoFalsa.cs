using PokeColecao.Core.Precos;

namespace PokeColecao.Core.Tests.Precos
{
    public class CotacaoFalsa : ICotacaoProvider
    {
        private readonly decimal? _valor;

        public CotacaoFalsa(decimal? valor)
        {
            _valor = valor;
        }

        public Task<decimal?> ObterCotacaoEmReaisAsync(string moeda, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_valor);
        }
    }
}