using System.ComponentModel.DataAnnotations;

namespace DungeonManager.Core.DTOs
{
    public class PersonagemDto
    {
        public int IdPersonagem { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string Classe { get; set; } = string.Empty;
        
        [StringLength(200)]
        public string Imagem { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string Descricao { get; set; } = string.Empty;
        
        public int CA { get; set; }
        
        public int BonusIniciativa { get; set; }
        
        public int Iniciativa { get; set; }
        
        public int HpMaximo { get; set; }
        
        public int HpAtual { get; set; }
        
        public bool IsPJ { get; set; } = true;
        
        public bool Status { get; set; } = true;
        
        public int Replica { get; set; } = 0;
        
        public DateTime DataCriacao { get; set; }
        
        public List<CondicaoDto> Condicoes { get; set; } = new List<CondicaoDto>();
    }

    public class CreatePersonagemDto
    {
        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string Classe { get; set; } = string.Empty;
        
        [StringLength(200)]
        public string Imagem { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string Descricao { get; set; } = string.Empty;
        
        public int CA { get; set; }
        
        public int BonusIniciativa { get; set; }
        
        public int HpMaximo { get; set; }
        
        public int HpAtual { get; set; }
        
        public bool IsPJ { get; set; } = true;
    }

    public class UpdatePersonagemDto
    {
        [StringLength(100)]
        public string? Nome { get; set; }
        
        [StringLength(50)]
        public string? Classe { get; set; }
        
        [StringLength(200)]
        public string? Imagem { get; set; }
        
        [StringLength(500)]
        public string? Descricao { get; set; }
        
        public int? CA { get; set; }
        
        public int? BonusIniciativa { get; set; }
        
        public int? HpMaximo { get; set; }
        
        public int? HpAtual { get; set; }
        
        public bool? Status { get; set; }
    }
}