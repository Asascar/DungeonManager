using System.ComponentModel.DataAnnotations;

namespace DungeonManager.Core.DTOs
{
    public class CombateDto
    {
        public int IdCombate { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;
        
        public List<PersonagemDto> Personagens { get; set; } = new List<PersonagemDto>();
        
        public int RodadaAtual { get; set; } = 1;
        
        public int TurnoAtual { get; set; } = 0;
        
        public PersonagemDto? UltimoDaRodada { get; set; }
        
        public DateTime DataInicio { get; set; }
        
        public DateTime? DataFim { get; set; }
        
        public bool Ativo { get; set; } = true;
        
        public PersonagemDto? PersonagemAtual { get; set; }
    }

    public class CreateCombateDto
    {
        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;
        
        public List<int> PersonagemIds { get; set; } = new List<int>();
    }

    public class UpdateCombateDto
    {
        [StringLength(100)]
        public string? Nome { get; set; }
        
        public bool? Ativo { get; set; }
    }
}