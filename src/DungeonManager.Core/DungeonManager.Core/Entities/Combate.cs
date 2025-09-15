using System.ComponentModel.DataAnnotations;

namespace DungeonManager.Core.Entities
{
    public class Combate
    {
        public int IdCombate { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;
        
        public List<Personagem> Personagens { get; set; } = new List<Personagem>();
        
        public int RodadaAtual { get; set; } = 1;
        
        public int TurnoAtual { get; set; } = 0;
        
        public Personagem? UltimoDaRodada { get; set; }
        
        public DateTime DataInicio { get; set; } = DateTime.Now;
        
        public DateTime? DataFim { get; set; }
        
        public bool Ativo { get; set; } = true;

        public Personagem? GetPersonagemAtual()
        {
            if (Personagens.Count == 0 || TurnoAtual >= Personagens.Count)
                return null;
            
            return Personagens[TurnoAtual];
        }

        public void AvancarTurno()
        {
            if (Personagens.Count == 0) return;

            var personagemAtual = GetPersonagemAtual();
            if (personagemAtual == UltimoDaRodada)
            {
                AvancarRodada();
            }
            else
            {
                TurnoAtual = (TurnoAtual + 1) % Personagens.Count;
            }
        }

        public void AvancarRodada()
        {
            RodadaAtual++;
            TurnoAtual = 0;
        }

        public void AdicionarPersonagem(Personagem personagem)
        {
            Personagens.Add(personagem);
            OrdenarPorIniciativa();
        }

        public void RemoverPersonagem(Personagem personagem)
        {
            Personagens.Remove(personagem);
            if (TurnoAtual >= Personagens.Count)
            {
                TurnoAtual = 0;
            }
        }

        public void OrdenarPorIniciativa()
        {
            Personagens = Personagens.OrderByDescending(p => p.Iniciativa).ToList();
        }

        public void SubirPersonagem(int index)
        {
            if (index > 0 && index < Personagens.Count)
            {
                var personagem = Personagens[index];
                Personagens.RemoveAt(index);
                Personagens.Insert(index - 1, personagem);
            }
        }

        public void DescerPersonagem(int index)
        {
            if (index >= 0 && index < Personagens.Count - 1)
            {
                var personagem = Personagens[index];
                Personagens.RemoveAt(index);
                Personagens.Insert(index + 1, personagem);
            }
        }
    }
}