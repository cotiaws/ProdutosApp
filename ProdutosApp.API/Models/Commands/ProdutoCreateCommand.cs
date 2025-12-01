using MediatR;
using ProdutosApp.API.Models.Queries;
using System.Windows.Input;

namespace ProdutosApp.API.Models.Commands
{
    /// <summary>
    /// Modelo de comando para criar um novo produto.
    /// </summary>
    public class ProdutoCreateCommand : IRequest<ProdutoQuery>
    {
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
        public decimal? Preco { get; set; }
        public int? Quantidade { get; set; }
    }
}
