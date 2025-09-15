using System.ComponentModel.DataAnnotations;

namespace DungeonManager.Core.Entities
{
    public class Personagem
    {
        public int IdPersonagem { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;
        
        [StringLength(200)]
        public string FilePath { get; set; } = string.Empty;
        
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
        
        public DateTime DataCriacao { get; set; } = DateTime.Now;
        
        public List<Condicao> Condicoes { get; set; } = new List<Condicao>();

        public Personagem Clone()
        {
            return new Personagem
            {
                IdPersonagem = this.IdPersonagem,
                Nome = this.Nome,
                FilePath = this.FilePath,
                Classe = this.Classe,
                Imagem = this.Imagem,
                Descricao = this.Descricao,
                CA = this.CA,
                BonusIniciativa = this.BonusIniciativa,
                Iniciativa = this.Iniciativa,
                HpMaximo = this.HpMaximo,
                HpAtual = this.HpAtual,
                IsPJ = this.IsPJ,
                Status = this.Status,
                Replica = this.Replica + 1,
                DataCriacao = this.DataCriacao,
                Condicoes = new List<Condicao>()
            };
        }

        public void ChangeStatus()
        {
            Status = !Status;
        }

        public int CountCondicao()
        {
            return Condicoes.Count;
        }

        public void AddCondicao(Condicao condicao)
        {
            Condicoes.Add(condicao);
        }

        public void RemoveCondicao(Condicao condicao)
        {
            Condicoes.Remove(condicao);
        }

        public override string ToString()
        {
            if (Replica > 0)
                return $"{Nome} ({Replica})";
            return Nome;
        }
    }
}