using PokeColecao.Infrastructure.TcgDex;

var http = new HttpClient
{
    BaseAddress = new Uri("https://api.tcgdex.net/")
};

var provider = new TcgDexExpansaoProvider(http);

var expansoes = await provider.ObterExpansoesAsync();

Console.WriteLine($"Total de expansões: {expansoes.Count}");

foreach (var e in expansoes.TakeLast(5))
{
    Console.WriteLine($"{e.Id} - {e.Nome} ({e.TotalOficial}/{e.TotalComSecretas})");
}