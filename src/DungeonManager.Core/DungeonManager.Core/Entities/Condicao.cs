using System.ComponentModel.DataAnnotations;

namespace DungeonManager.Core.Entities
{
    public class Condicao
    {
        public int IdCondicao { get; set; }
        
        public int DuracaoAtual { get; set; }
        
        public int Valor { get; set; }
        
        public Efeito Efeito { get; set; } = new Efeito();

        public override string ToString()
        {
            return $"{Efeito.Nome} de valor {Valor} e duração {DuracaoAtual}";
        }
    }
}