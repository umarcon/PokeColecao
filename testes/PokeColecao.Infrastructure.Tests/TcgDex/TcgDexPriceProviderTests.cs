using PokeColecao.Core.Cartas;
using PokeColecao.Infrastructure.TcgDex;

namespace PokeColecao.Infrastructure.Tests.TcgDex
{
    public class TcgDexPriceProviderTests
    {
        [Fact]
        public async Task ObterPreco_VarianteInexistente_RetornaNulo()
        {
            var json = """
            {
              "id": "me06-001",
              "variants": { "normal": true, "reverse": true, "holo": false },
              "pricing": { "cardmarket": { "unit": "EUR", "trend": 0.02 } }
            }
            """;

            var http = new HttpClient(new HandlerFalso(json))
            {
                BaseAddress = new Uri("https://teste/")
            };

            var provider = new TcgDexPriceProvider(http);

            var preco = await provider.ObterPrecoAsync("me06-001", Variante.Holo);

            Assert.Null(preco);
        }
    }
}