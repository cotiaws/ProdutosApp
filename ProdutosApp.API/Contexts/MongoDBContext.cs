using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using ProdutosApp.API.Entities;

namespace ProdutosApp.API.Contexts
{
    /// <summary>
    /// Classe de contexto para conexão com o MongoDB
    /// </summary>
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MongoDbConnection");
            var databaseName = configuration["MongoDb:Database"];

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<Produto> Produtos
            => _database.GetCollection<Produto>("Produtos");
    }
}