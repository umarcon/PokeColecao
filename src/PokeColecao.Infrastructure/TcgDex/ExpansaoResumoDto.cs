using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using PokeColecao.Core.Expansoes;

namespace PokeColecao.Infrastructure.TcgDex
{
    
    public record CardCountDto(int Official, int Total);

    public record ExpansaoResumoDto(string Id, string Name, CardCountDto CardCount);

    public class TcgDexExpansaoProvider : IExpansaoProvider
    {
        private readonly HttpClient _http;

        public TcgDexExpansaoProvider(HttpClient http)
        {
            _http = http;
        }

        public async Task<IReadOnlyList<Expansao>> ObterExpansoesAsync(CancellationToken cancellationToken = default)
        {
            var dtos = await _http.GetFromJsonAsync<List<ExpansaoResumoDto>>("v2/pt/sets", cancellationToken);

            if (dtos is null)
                return [];

            var expansoes = new List<Expansao>();

            foreach (var dto in dtos)
            {
                expansoes.Add(new Expansao
                {
                    Id = dto.Id,
                    Nome = dto.Name,
                    TotalOficial = dto.CardCount.Official,
                    TotalComSecretas = dto.CardCount.Total
                });
            }

            return expansoes;
        }
    }

}
