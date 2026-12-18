using System;
using System.Collections.Generic;
using System.Text;

using PokeColecao.Core.Cartas;
using PokeColecao.Core.Inventario;

namespace PokeColecao.Core.Tests.Inventario
{
    public class ItemColecaoTests
    {
        [Fact]
        public void Construtor_ComDadosValidos_CriaItem()
        {
            var item = new ItemColecao("me06-001", Variante.Reverse, 2);

            Assert.Equal("me06-001", item.IdCarta);
            Assert.Equal(Variante.Reverse, item.Variante);
            Assert.Equal(2, item.Quantidade);
        }

        [Fact]
        public void Construtor_SemIdCarta_LancaExcecao()
        {
            Assert.Throws<ArgumentException>(() => new ItemColecao("", Variante.Reverse, 2));
        }

        [Fact]
        public void Construtor_ComDuasVariantes_LancaExcecao()
        {
            var duasVariantes = Variante.Normal | Variante.Holo;

            Assert.Throws<ArgumentException>(() => new ItemColecao("me06-001", duasVariantes, 1));
        }

        [Fact]
        public void Construtor_ComQuantidadeZero_LancaExcecao()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ItemColecao("me06-001", Variante.Reverse, 0));
        }
    }
}
