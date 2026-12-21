using System.Globalization;
using System.Net.Http.Json;

using PokeColecao.Core.Precos;

using static System.Net.Mime.MediaTypeNames;

namespace PokeColecao.Infrastructure.AwesomeApi
{
    public class CotacaoDto
    {
        public string? Bid { get; set; }
    }

    public class AwesomeApiCotacaoProvider : ICotacaoProvider
    {
        private readonly HttpClient _http;

        public AwesomeApiCotacaoProvider(HttpClient http)
        {
            _http = http;
        }

        public async Task<decimal?> ObterCotacaoEmReaisAsync(string moeda, CancellationToken cancellationToken = default)
        {
            if (moeda == "BRL")
                return 1m;

            var dados = await _http.GetFromJsonAsync<Dictionary<string, CotacaoDto>>($"json/last/{moeda}-BRL", cancellationToken);

            if (dados is null || !dados.TryGetValue($"{moeda}BRL", out var cotacao))
                return null;

            if (!decimal.TryParse(cotacao.Bid, NumberStyles.Number, CultureInfo.InvariantCulture, out var valor))
                return null;

            return valor;
        }
    }
}