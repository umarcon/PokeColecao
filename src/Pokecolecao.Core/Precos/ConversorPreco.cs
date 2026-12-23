namespace PokeColecao.Core.Precos
{
    public class ConversorPreco
    {
        private readonly ICotacaoProvider _cotacao;

        public ConversorPreco(ICotacaoProvider cotacao)
        {
            _cotacao = cotacao;
        }

        public async Task<decimal?> ConverterParaReaisAsync(PrecoCarta preco, CancellationToken cancellationToken = default)
        {
            var cotacao = await _cotacao.ObterCotacaoEmReaisAsync(preco.Moeda, cancellationToken);

            // SUA VEZ (duas linhas):
            // 1) se a cotação for nula, devolva null
            // 2) devolva Math.Round(preco.Valor * cotacao.Value, 2, MidpointRounding.AwayFromZero)
            if (cotacao is null)
                return null;

            var valorReal = Math.Round(preco.Valor * cotacao.Value, 2, MidpointRounding.AwayFromZero);

            return valorReal;
        }
    }
}