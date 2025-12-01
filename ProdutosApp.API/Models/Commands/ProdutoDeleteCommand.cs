using MediatR;
using ProdutosApp.API.Models.Queries;

namespace ProdutosApp.API.Models.Commands
{
    /// <summary>
    /// Modelo de comando para deletar um produto.
    /// </summary>
    public class ProdutoDeleteCommand : IRequest<ProdutoQuery>
    {
        public Guid? Id { get; set; }
    }
}
