using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProdutosApp.API.Models.Commands;
using ProdutosApp.API.Models.Queries;
using ProdutosApp.API.Repositories;

namespace ProdutosApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoController (
        IMediator mediator, 
        IMapper mapper, 
        ProdutoRepositoryMongoDB produtoRepository) : ControllerBase
    {
        [HttpPost("criar")]
        [ProducesResponseType(typeof(ProdutoQuery), 201)]
        public async Task<IActionResult> Criar([FromBody] ProdutoCreateCommand command)
        {
            var response = await mediator.Send(command);
            return StatusCode(201, response);
        }

        [HttpPost("alterar")]
        [ProducesResponseType(typeof(ProdutoQuery), 200)]
        public async Task<IActionResult> Alterar([FromBody] ProdutoUpdateCommand command)
        {
            var response = await mediator.Send(command);
            return StatusCode(200, response);
        }

        [HttpDelete("excluir/{id}")]
        [ProducesResponseType(typeof(ProdutoQuery), 200)]
        public async Task<IActionResult> Excluir(Guid id)
        {
            var command = new ProdutoDeleteCommand { Id = id };

            var response = await mediator.Send(command);
            return StatusCode(200, response);
        }

        [HttpGet("listar")]
        [ProducesResponseType(typeof(List<ProdutoQuery>), 200)]
        public async Task<IActionResult> Listar()
        {
            var produtos = await produtoRepository.GetAllAsync();
            var response = mapper.Map<List<ProdutoQuery>>(produtos);

            return StatusCode(200, response);
        }

        [HttpGet("obter/{id}")]
        [ProducesResponseType(typeof(ProdutoQuery), 200)]
        public async Task<IActionResult> Obter(Guid id)
        {
            var produto = await produtoRepository.GetByIdAsync(id);
            var response = mapper.Map<ProdutoQuery>(produto);

            return StatusCode(200, response);
        }
    }
}
