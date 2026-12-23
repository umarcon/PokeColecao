using PokeColecao.Core.Precos;

namespace PokeColecao.Core.Tests.Precos
{
    public class ConversorPrecoTests
    {
        [Fact]
        public async Task Converter_ValorComum_MultiplicaEArredonda()
        {
            var conversor = new ConversorPreco(new CotacaoFalsa(5.6641m));
            var preco = new PrecoCarta(0.10m, "USD", "TCGPlayer", DateTimeOffset.UtcNow);

            var resultado = await conversor.ConverterParaReaisAsync(preco);

            Assert.Equal(0.57m, resultado);
        }

        [Fact]
        public async Task Converter_ValorNoMeio_ArredondaParaCima()
        {
            var conversor = new ConversorPreco(new CotacaoFalsa(0.5m));
            var preco = new PrecoCarta(0.25m, "USD", "TCGPlayer", DateTimeOffset.UtcNow);

            var resultado = await conversor.ConverterParaReaisAsync(preco);

            Assert.Equal(0.13m, resultado);
        }

        [Fact]
        public async Task Converter_SemCotacao_RetornaNulo()
        {
            var conversor = new ConversorPreco(new CotacaoFalsa(null));
            var preco = new PrecoCarta(0.10m, "USD", "TCGPlayer", DateTimeOffset.UtcNow);

            var resultado = await conversor.ConverterParaReaisAsync(preco);

            Assert.Null(resultado);
        }


    }
}