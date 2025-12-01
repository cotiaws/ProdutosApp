using AutoMapper;
using ProdutosApp.API.Entities;
using ProdutosApp.API.Models.Commands;
using ProdutosApp.API.Models.Queries;

namespace ProdutosApp.API.Profiles
{
    /// <summary>
    /// Classe para mapeamento do AutoMapper
    /// </summary>
    public class ProfileMap : Profile
    {
        public ProfileMap()
        {
            CreateMap<ProdutoCreateCommand, Produto>();
            CreateMap<ProdutoUpdateCommand, Produto>();
            CreateMap<Produto, ProdutoQuery>().ReverseMap();
        }
    }
}
