using System.Net.Http.Json;

using PokeColecao.Core.Cartas;
using PokeColecao.Core.Precos;

namespace PokeColecao.Infrastructure.TcgDex
{
    public class TcgDexPriceProvider : IPriceProvider
    {
        private readonly HttpClient _http;

        public TcgDexPriceProvider(HttpClient http)
        {
            _http = http;
        }

        public async Task<PrecoCarta?> ObterPrecoAsync(string idCarta, Variante variante, CancellationToken cancellationToken = default)
        {
            if (!variante.EhUnica())
                throw new ArgumentException("Informe exatamente uma variante.", nameof(variante));

            var carta = await _http.GetFromJsonAsync<CartaDto>($"v2/pt/cards/{idCarta}", cancellationToken);

            if (!VarianteExiste(carta, variante))
                return null;

            // 1) Principal: TCGPlayer
            var tcg = carta?.Pricing?.Tcgplayer;
            if (tcg is not null)
            {
                var bloco = EscolherBlocoTcgPlayer(tcg, variante);
                if (bloco?.MarketPrice is decimal valorTcg && valorTcg > 0)
                    return new PrecoCarta(valorTcg, "USD", "TCGPlayer", DateTimeOffset.UtcNow);
            }

            // 2) Reserva: Cardmarket
            var cm = carta?.Pricing?.Cardmarket;
            if (cm is not null)
            {
                decimal? valorCm = null;

                switch (variante)
                {
                    case Variante.Normal:
                        valorCm = cm.Trend;
                        break;

                    case Variante.Holo:
                        valorCm = cm.Trend;
                        break;

                    case Variante.Reverse:
                        valorCm = cm.TrendHolo;
                        break;
                }

                if (valorCm is decimal v && v > 0)
                    return new PrecoCarta(v, "EUR", "Cardmarket", DateTimeOffset.UtcNow);
            }

            // 3) Sem preço em nenhum lugar
            return null;
        }

        private static TcgPlayerVarianteDto? EscolherBlocoTcgPlayer(TcgPlayerDto tcg, Variante variante)
        {
            switch (variante)
            {
                case Variante.Normal:
                    return tcg.Normal;

                case Variante.Reverse:
                    return tcg.ReverseHolofoil;

                case Variante.Holo:
                    return tcg.Holofoil;

                default:
                    return null;
            }
        }

        private static bool VarianteExiste(CartaDto? carta, Variante variante)
        {
            var variantes = carta?.Variants;

            if (variantes is null)
                return true;

            switch (variante)
            {
                case Variante.Normal:
                    return variantes.Normal;

                case Variante.Reverse:
                    return variantes.Reverse;

                case Variante.Holo:
                    return variantes.Holo;

                default:
                    return false;
            }
        }
    }
}