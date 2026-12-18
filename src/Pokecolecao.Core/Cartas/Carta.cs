using System;
using System.Collections.Generic;
using System.Text;

namespace PokeColecao.Core.Cartas
{
    public class Carta
    {
        public required string Id { get; set; }
        public required string Nome { get; set; }
        public required string IdColecao { get; set; }
        public required string Numero { get; set; }
        public required string Idioma { get; set; }
        public string? ImagemUrl { get; set; }
    }
}
