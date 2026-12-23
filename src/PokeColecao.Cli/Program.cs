using System.Globalization;

using PokeColecao.Core.Cartas;
using PokeColecao.Core.Precos;
using PokeColecao.Infrastructure.AwesomeApi;
using PokeColecao.Infrastructure.TcgDex;

var httpTcgDex = new HttpClient
{
    BaseAddress = new Uri("https://api.tcgdex.net/")
};

var httpAwesome = new HttpClient
{
    BaseAddress = new Uri("https://economia.awesomeapi.com.br/")
};

var precoProvider = new TcgDexPriceProvider(httpTcgDex);
var cotacaoProvider = new AwesomeApiCotacaoProvider(httpAwesome);
var conversor = new ConversorPreco(cotacaoProvider);

var brasil = new CultureInfo("pt-BR");

await Mostrar("Normal", Variante.Normal);
await Mostrar("Reverse", Variante.Reverse);
await Mostrar("Holo", Variante.Holo);

async Task Mostrar(string rotulo, Variante variante)
{
    var preco = await precoProvider.ObterPrecoAsync("me06-001", variante);

    if (preco is null)
    {
        Console.WriteLine($"{rotulo}: sem preço");
        return;
    }

    var emReais = await conversor.ConverterParaReaisAsync(preco);

    if (emReais is null)
    {
        Console.WriteLine($"{rotulo}: {preco.Valor} {preco.Moeda} (sem cotação)");
        return;
    }

    Console.WriteLine($"{rotulo}: {emReais.Value.ToString("C", brasil)}  ({preco.Valor} {preco.Moeda} - {preco.Fonte})");
}