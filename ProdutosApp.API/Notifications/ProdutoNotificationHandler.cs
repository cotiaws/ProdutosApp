using AutoMapper;
using MediatR;
using ProdutosApp.API.Entities;
using ProdutosApp.API.Repositories;

namespace ProdutosApp.API.Notifications
{
    /// <summary>
    /// Classe para executar as operações no banco de dados NoSQL
    /// </summary>
    public class ProdutoNotificationHandler(
            IMapper mapper,
            ProdutoRepositoryMongoDB produtoRepository
        ) : INotificationHandler<ProdutoNotification>
    {
        public async Task Handle(ProdutoNotification notification, CancellationToken cancellationToken)
        {
            var produto = mapper.Map<Produto>(notification.Produto);

            switch(notification.Action)
            {
                case ActionNotification.Created:
                    await produtoRepository.CreateAsync(produto);
                    break;

                case ActionNotification.Updated:
                    await produtoRepository.UpdateAsync(produto);
                    break;

                case ActionNotification.Deleted:
                    await produtoRepository.DeleteAsync(produto.Id.Value);
                    break;
            }
        }
    }
}
