using System;
using System.Collections.Generic;
using System.Text;

using PokeColecao.Core.Cartas;

namespace PokeColecao.Core.Inventario
{
    public class ItemColecao
    {
        public int Id { get; private set; }
        public string IdCarta { get; private set; }
        public Variante Variante { get; private set; }
        public int Quantidade { get; private set; }
        public DateTimeOffset AdicionadoEm { get; private set; }

        public ItemColecao(string idCarta, Variante variante, int quantidade)
        {
            // Validação 1: idCarta não pode ser vazio
            if (string.IsNullOrWhiteSpace(idCarta))
                throw new ArgumentException("O id da carta é obrigatório.", nameof(idCarta));

            // Validação 2: variante precisa ser exatamente uma
            if (!EhVarianteUnica(variante))
                throw new ArgumentException("Informe exatamente uma variante.", nameof(variante));

            // Validação 3: quantidade precisa ser >= 1
            if (quantidade < 1)
                throw new ArgumentOutOfRangeException(nameof(quantidade), "A quantidade deve ser no mínimo 1.");

            IdCarta = idCarta;
            Variante = variante;
            Quantidade = quantidade;
            AdicionadoEm = DateTimeOffset.UtcNow;
        }

        private static bool EhVarianteUnica(Variante v)
        {
            int valor = (int)v;
            return valor != 0 && (valor & (valor - 1)) == 0;
        }
    }
}
