using Microsoft.EntityFrameworkCore;

using PokeColecao.Core.Expansoes;

namespace PokeColecao.Infrastructure.Dados
{
    public class PokeColecaoDbContext : DbContext
    {
        public PokeColecaoDbContext(DbContextOptions<PokeColecaoDbContext> options)
            : base(options)
        {
        }

        public DbSet<Expansao> Expansoes => Set<Expansao>();
    }
}