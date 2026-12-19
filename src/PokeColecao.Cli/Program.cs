using PokeColecao.Core.Cartas;
using PokeColecao.Core.Precos;
using PokeColecao.Infrastructure.TcgDex;

var http = new HttpClient
{
    BaseAddress = new Uri("https://api.tcgdex.net/")
};

var precoProvider = new TcgDexPriceProvider(http);

var normal = await precoProvider.ObterPrecoAsync("me06-001", Variante.Normal);
var reverse = await precoProvider.ObterPrecoAsync("me06-001", Variante.Reverse);
var holo = await precoProvider.ObterPrecoAsync("me06-001", Variante.Holo);

Console.WriteLine($"Normal:  {Formatar(normal)}");
Console.WriteLine($"Reverse: {Formatar(reverse)}");
Console.WriteLine($"Holo:    {Formatar(holo)}");

static string Formatar(PrecoCarta? preco)
{
    if (preco is null)
        return "sem preço";

    return $"{preco.Valor} {preco.Moeda} ({preco.Fonte})";
}