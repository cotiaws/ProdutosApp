using MediatR;
using ProdutosApp.API.Models.Queries;

namespace ProdutosApp.API.Notifications
{
    /// <summary>
    /// Camada de notificação para que o MediatR possa
    /// executar os comandos no banco NoSQL
    /// </summary>
    public class ProdutoNotification : INotification
    {
        public ProdutoQuery? Produto { get; set; }
        public ActionNotification Action { get; set; }
    }

    public enum ActionNotification
    {
        Created = 1, //Criação
        Updated = 2, //Edição
        Deleted = 3, //Exclusão
    }
}
