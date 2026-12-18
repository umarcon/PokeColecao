using System;
using System.Collections.Generic;
using System.Text;

namespace PokeColecao.Core.Cartas
{
    [Flags]
    public enum Variante
    {
        Nenhuma = 0,
        Normal = 1,
        Reverse = 2,
        Holo = 4,
        PrimeiraEdicao = 8,
        Promo = 16
    }

    public class Carta
    {
        public required string Id { get; set; }
        public required string Nome { get; set; }
        public required string IdColecao { get; set; }
        public required string Numero { get; set; }
        public required string Idioma { get; set; }
        public string? ImagemUrl { get; set; }
        public Variante VariantesDisponiveis { get; set; }
    }
}
