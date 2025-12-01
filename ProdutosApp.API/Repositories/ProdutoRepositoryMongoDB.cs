using MongoDB.Driver;
using ProdutosApp.API.Contexts;
using ProdutosApp.API.Entities;

namespace ProdutosApp.API.Repositories
{
    /// <summary>
    /// Repositório de dados para produtos no MongoDB
    /// </summary>
    public class ProdutoRepositoryMongoDB
    {
        private readonly IMongoCollection<Produto> _collection;

        public ProdutoRepositoryMongoDB(MongoDbContext mongoDbContext)
        {
            _collection = mongoDbContext.Produtos;
        }

        public async Task CreateAsync(Produto produto)
        {
            await _collection.InsertOneAsync(produto);
        }

        public async Task<List<Produto>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task<Produto?> GetByIdAsync(Guid id)
        {
            return await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateAsync(Produto produto)
        {
            var result = await _collection.ReplaceOneAsync(
                x => x.Id == produto.Id, produto
            );

            return result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var result = await _collection.DeleteOneAsync(x => x.Id == id);

            return result.DeletedCount > 0;
        }
    }
}