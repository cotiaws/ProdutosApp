using MediatR;
using ProdutosApp.API.Models.Queries;

namespace ProdutosApp.API.Models.Commands
{
    /// <summary>
    /// Modelo de comando para atualizar um produto.
    /// </summary>
    public class ProdutoUpdateCommand : IRequest<ProdutoQuery>
    {
        public Guid? Id { get; set; }
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
        public decimal? Preco { get; set; }
        public int? Quantidade { get; set; }
    }
}
