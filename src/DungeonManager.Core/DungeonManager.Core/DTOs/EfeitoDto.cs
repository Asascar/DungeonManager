using System.ComponentModel.DataAnnotations;

namespace DungeonManager.Core.DTOs
{
    public class EfeitoDto
    {
        public int IdEfeito { get; set; }
        
        [StringLength(200)]
        public string FilePath { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;
        
        public int DuracaoPadrao { get; set; }
        
        public bool IsPositivo { get; set; }
        
        [StringLength(50)]
        public string AtributoAfetado { get; set; } = string.Empty;
        
        public bool IsContinuo { get; set; }
    }

    public class CreateEfeitoDto
    {
        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;
        
        public int DuracaoPadrao { get; set; }
        
        public bool IsPositivo { get; set; }
        
        [Required]
        [StringLength(50)]
        public string AtributoAfetado { get; set; } = string.Empty;
        
        public bool IsContinuo { get; set; }
    }
}