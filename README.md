# PokeColecao

Aplicativo em C# para catalogar uma coleção de cartas Pokémon TCG e acompanhar o valor de mercado de cada carta.

> Projeto pessoal de estudo e portfólio. Não oficial e sem vínculo com The Pokémon Company, Nintendo, Creatures ou Game Freak.

## Status

Em desenvolvimento. Hoje o projeto já:
- busca as expansões na API TCGdex
- obtém o preço de uma carta por variante (normal, reverse, holo), com TCGPlayer como fonte principal e Cardmarket como reserva

## Tecnologias

- .NET 10 / C#
- xUnit
- API [TCGdex](https://tcgdex.dev)

## Estrutura

    src/
      PokeColecao.Core            regras e entidades, sem dependências externas
      PokeColecao.Infrastructure  integração com a TCGdex
      PokeColecao.Cli             console para testes manuais
    testes/
      PokeColecao.Core.Tests
      PokeColecao.Infrastructure.Tests

## Como rodar

    dotnet test
    dotnet run --project src/PokeColecao.Cli