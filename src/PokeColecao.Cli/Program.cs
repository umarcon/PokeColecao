using Microsoft.EntityFrameworkCore;

using PokeColecao.Infrastructure.Dados;
using PokeColecao.Infrastructure.TcgDex;

var httpTcgDex = new HttpClient
{
    BaseAddress = new Uri("https://api.tcgdex.net/")
};

var expansaoProvider = new TcgDexExpansaoProvider(httpTcgDex);

var opcoes = new DbContextOptionsBuilder<PokeColecaoDbContext>()
    .UseSqlite("Data Source=pokecolecao.db")
    .Options;

using var db = new PokeColecaoDbContext(opcoes);

db.Database.EnsureCreated();

if (!db.Expansoes.Any())
{
    Console.WriteLine("Banco vazio. Buscando expansões na API...");
    var expansoes = await expansaoProvider.ObterExpansoesAsync();
    db.Expansoes.AddRange(expansoes);
    await db.SaveChangesAsync();
}

Console.WriteLine($"Expansões no banco: {db.Expansoes.Count()}");

var reinado = db.Expansoes.FirstOrDefault(e => e.Id == "me06");
Console.WriteLine($"Busca local: {reinado?.Nome}");