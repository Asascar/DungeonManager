using DungeonManager.Core.DTOs;
using DungeonManager.Core.Entities;

namespace DungeonManager.Core.Mappers
{
    public static class PersonagemMapper
    {
        public static PersonagemDto ToDto(Personagem personagem)
        {
            return new PersonagemDto
            {
                IdPersonagem = personagem.IdPersonagem,
                Nome = personagem.Nome,
                Classe = personagem.Classe,
                Imagem = personagem.Imagem,
                Descricao = personagem.Descricao,
                CA = personagem.CA,
                BonusIniciativa = personagem.BonusIniciativa,
                Iniciativa = personagem.Iniciativa,
                HpMaximo = personagem.HpMaximo,
                HpAtual = personagem.HpAtual,
                IsPJ = personagem.IsPJ,
                Status = personagem.Status,
                Replica = personagem.Replica,
                DataCriacao = personagem.DataCriacao,
                Condicoes = personagem.Condicoes.Select(CondicaoMapper.ToDto).ToList()
            };
        }

        public static Personagem ToEntity(CreatePersonagemDto dto)
        {
            return new Personagem
            {
                Nome = dto.Nome,
                Classe = dto.Classe,
                Imagem = dto.Imagem,
                Descricao = dto.Descricao,
                CA = dto.CA,
                BonusIniciativa = dto.BonusIniciativa,
                HpMaximo = dto.HpMaximo,
                HpAtual = dto.HpAtual,
                IsPJ = dto.IsPJ,
                Status = true,
                Replica = 0,
                DataCriacao = DateTime.Now
            };
        }

        public static void UpdateEntity(Personagem entity, UpdatePersonagemDto dto)
        {
            if (!string.IsNullOrEmpty(dto.Nome))
                entity.Nome = dto.Nome;
            
            if (!string.IsNullOrEmpty(dto.Classe))
                entity.Classe = dto.Classe;
            
            if (!string.IsNullOrEmpty(dto.Imagem))
                entity.Imagem = dto.Imagem;
            
            if (!string.IsNullOrEmpty(dto.Descricao))
                entity.Descricao = dto.Descricao;
            
            if (dto.CA.HasValue)
                entity.CA = dto.CA.Value;
            
            if (dto.BonusIniciativa.HasValue)
                entity.BonusIniciativa = dto.BonusIniciativa.Value;
            
            if (dto.HpMaximo.HasValue)
                entity.HpMaximo = dto.HpMaximo.Value;
            
            if (dto.HpAtual.HasValue)
                entity.HpAtual = dto.HpAtual.Value;
            
            if (dto.Status.HasValue)
                entity.Status = dto.Status.Value;
        }
    }
}