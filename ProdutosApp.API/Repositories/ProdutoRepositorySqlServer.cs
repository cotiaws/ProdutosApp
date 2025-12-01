using Microsoft.EntityFrameworkCore;
using ProdutosApp.API.Contexts;
using ProdutosApp.API.Entities;

namespace ProdutosApp.API.Repositories
{
    /// <summary>
    /// Repositório de dados para produtos no SqlServer
    /// </summary>
    public class ProdutoRepositorySqlServer
    {
        private readonly SqlServerContext _context;

        public ProdutoRepositorySqlServer(SqlServerContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Produto produto)
        {
            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Produto>> GetAllAsync()
        {
            return await _context.Produtos
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Produto?> GetByIdAsync(Guid id)
        {
            return await _context.Produtos
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> UpdateAsync(Produto produto)
        {
            var exists = await _context.Produtos
                .AnyAsync(x => x.Id == produto.Id);

            if (!exists)
                return false;

            _context.Produtos.Update(produto);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.Produtos.FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                return false;

            _context.Produtos.Remove(entity);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
