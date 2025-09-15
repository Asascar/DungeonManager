using System.ComponentModel.DataAnnotations;

namespace DungeonManager.Core.Entities
{
    public class Efeito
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

        public override string ToString()
        {
            return Nome;
        }
    }
}