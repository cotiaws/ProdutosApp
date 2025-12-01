namespace ProdutosApp.API.Models.Queries
{
    /// <summary>
    /// Modelo de consulta para produtos.
    /// </summary>
    public class ProdutoQuery
    {
        public Guid? Id { get; set; }
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
        public decimal? Preco { get; set; }
        public int? Quantidade { get; set; }
        public decimal? Total { get { return Preco * Quantidade; } }
        public DateTime? DataHoraCriacao { get; set; }
    }
}
