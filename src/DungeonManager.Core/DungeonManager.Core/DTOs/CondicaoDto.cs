using System.ComponentModel.DataAnnotations;

namespace DungeonManager.Core.DTOs
{
    public class CondicaoDto
    {
        public int IdCondicao { get; set; }
        
        public int DuracaoAtual { get; set; }
        
        public int Valor { get; set; }
        
        public EfeitoDto Efeito { get; set; } = new EfeitoDto();
    }

    public class CreateCondicaoDto
    {
        [Required]
        public int EfeitoId { get; set; }
        
        [Required]
        public int Duracao { get; set; }
        
        [Required]
        public int Valor { get; set; }
    }
}