using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ProdutosApp.API.Entities
{
    public class Produto
    {
        [Key]
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid? Id { get; set; }

        [Required]
        [Column("Nome")]
        [BsonElement("nome")]
        public string? Nome { get; set; }

        [Required]
        [Column("Descricao")]
        [BsonElement("descricao")]
        public string? Descricao { get; set; }

        [Required]
        [Precision(18, 2)]
        [Column("Preco", TypeName = "decimal(18,2)")]
        [BsonElement("preco")]
        public decimal? Preco { get; set; }

        [Required]
        [Column("Quantidade")]
        [BsonElement("quantidade")]
        public int? Quantidade { get; set; }

        [Required]
        [Column("DataHoraCriacao")]
        [BsonElement("dataHoraCriacao")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? DataHoraCriacao { get; set; }
    }
}
