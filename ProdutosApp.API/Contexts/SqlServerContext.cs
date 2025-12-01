using Microsoft.EntityFrameworkCore;
using ProdutosApp.API.Entities;

namespace ProdutosApp.API.Contexts
{
    /// <summary>
    /// Classe de contexto para conexão com o SqlServer
    /// </summary>
    public class SqlServerContext : DbContext
    {
        public SqlServerContext(DbContextOptions<SqlServerContext> options)
            : base(options)
        {
        }

        public DbSet<Produto> Produtos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Produto>()
                .ToTable("Produtos");
        }
    }
}