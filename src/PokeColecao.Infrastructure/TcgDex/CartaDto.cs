using System.Text.Json.Serialization;

namespace PokeColecao.Infrastructure.TcgDex
{
    // Nível 1: a carta
    public class CartaDto
    {
        public string Id { get; set; } = "";
        public PricingDto? Pricing { get; set; }
        public VariantsDto? Variants { get; set; }
    }

    // Nível 2: o bloco "pricing"
    public class PricingDto
    {
        public TcgPlayerDto? Tcgplayer { get; set; }
        public CardmarketDto? Cardmarket { get; set; }
    }

    // Nível 3a: o bloco "tcgplayer"
    public class TcgPlayerDto
    {
        public string? Unit { get; set; }
        public TcgPlayerVarianteDto? Normal { get; set; }

        [JsonPropertyName("reverse-holofoil")]
        public TcgPlayerVarianteDto? ReverseHolofoil { get; set; }

        public TcgPlayerVarianteDto? Holofoil { get; set; }

        public TcgPlayerVarianteDto? Promo { get; set; }
    }

    // Nível 4: dentro de "normal", "reverse-holofoil" etc.
    public class TcgPlayerVarianteDto
    {
        public decimal? MarketPrice { get; set; }
    }

    // Nível 3b: o bloco "cardmarket"
    public class CardmarketDto
    {
        public string? Unit { get; set; }
        public decimal? Trend { get; set; }

        [JsonPropertyName("trend-holo")]
        public decimal? TrendHolo { get; set; }
    }

    public class VariantsDto
    {
        public bool Normal { get; set; }
        public bool Reverse { get; set; }
        public bool Holo { get; set; }
    }
}