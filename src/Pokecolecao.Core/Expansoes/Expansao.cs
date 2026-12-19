using System;
using System.Collections.Generic;
using System.Text;

namespace PokeColecao.Core.Expansoes
{
    public class Expansao
    {
        public required string Id { get; set; }
        public required string Nome { get; set; }
        public required int TotalOficial { get; set; }
        public required int TotalComSecretas { get; set; }
    }
}
