using AutoMapper;
using MediatR;
using ProdutosApp.API.Entities;
using ProdutosApp.API.Models.Commands;
using ProdutosApp.API.Models.Queries;
using ProdutosApp.API.Notifications;
using ProdutosApp.API.Repositories;

namespace ProdutosApp.API.RequestHandlers
{
    /// <summary>
    /// Classe do MediatR para manipulação de requests relacionadas a produtos.
    /// </summary>
    public class ProdutoRequestHandler (
            IMediator mediator, 
            IMapper mapper, 
            ProdutoRepositorySqlServer produtoRepository) : 
        IRequestHandler<ProdutoCreateCommand, ProdutoQuery>,
        IRequestHandler<ProdutoUpdateCommand, ProdutoQuery>,
        IRequestHandler<ProdutoDeleteCommand, ProdutoQuery>
    {
        public async Task<ProdutoQuery> Handle(ProdutoCreateCommand request, CancellationToken cancellationToken)
        {
            var produto = mapper.Map<Produto>(request); //capturar os dados

            produto.Id = Guid.NewGuid(); //gerar um novo Id
            produto.DataHoraCriacao = DateTime.UtcNow; //definir a data de criação

            await produtoRepository.CreateAsync(produto); //gravar no banco

            var produtoQuery = mapper.Map<ProdutoQuery>(produto);

            var notification = new ProdutoNotification //gerando uma notificação
            {
                Action = ActionNotification.Created,
                Produto = produtoQuery
            };

            await mediator.Publish(notification); //enviar a notificação

            return produtoQuery; //retornar o resultado
        }

        public async Task<ProdutoQuery> Handle(ProdutoUpdateCommand request, CancellationToken cancellationToken)
        {
            var produto = await produtoRepository.GetByIdAsync(request.Id.Value); //verificar se o registro existe
            if (produto == null)
                throw new ApplicationException("Produto não encontrado para edição.");

            mapper.Map(request, produto); //mapear os dados para atualização

            await produtoRepository.UpdateAsync(produto); //atualizar o registro

            var produtoQuery = mapper.Map<ProdutoQuery>(produto);

            var notification = new ProdutoNotification //gerando uma notificação
            {
                Action = ActionNotification.Updated,
                Produto = produtoQuery
            };

            await mediator.Publish(notification); //enviar a notificação

            return produtoQuery; //retornar o resultado
        }

        public async Task<ProdutoQuery> Handle(ProdutoDeleteCommand request, CancellationToken cancellationToken)
        {
            var produto = await produtoRepository.GetByIdAsync(request.Id.Value); //verificar se o registro existe
            if (produto == null)
                throw new ApplicationException("Produto não encontrado para exclusão.");

            await produtoRepository.DeleteAsync(produto.Id.Value); //deletar o registro

            var produtoQuery = mapper.Map<ProdutoQuery>(produto);

            var notification = new ProdutoNotification //gerando uma notificação
            {
                Action = ActionNotification.Deleted,
                Produto = produtoQuery
            };

            await mediator.Publish(notification); //enviar a notificação

            return produtoQuery; //retornar o resultado
        }
    }
}
