using PokeColecao.Core.Cartas;

namespace PokeColecao.Core.Tests.Cartas
{
    public class VarianteExtensionsTests
    {
        [Theory]
        [InlineData(Variante.Normal, true)]
        [InlineData(Variante.Promo, true)]
        [InlineData(Variante.Nenhuma, false)]
        [InlineData(Variante.Normal | Variante.Holo, false)]
        [InlineData(Variante.Reverse, true)]
        [InlineData(Variante.Promo | Variante.PrimeiraEdicao | Variante.Holo, false)]
        public void EhUnica_RetornaEsperado(Variante variante, bool esperado)
        {
            Assert.Equal(esperado, variante.EhUnica());
        }
    }
}