using DungeonManager.Core.DTOs;
using DungeonManager.Core.Entities;

namespace DungeonManager.Core.Mappers
{
    public static class CombateMapper
    {
        public static CombateDto ToDto(Combate combate)
        {
            return new CombateDto
            {
                IdCombate = combate.IdCombate,
                Nome = combate.Nome,
                Personagens = combate.Personagens.Select(PersonagemMapper.ToDto).ToList(),
                RodadaAtual = combate.RodadaAtual,
                TurnoAtual = combate.TurnoAtual,
                UltimoDaRodada = combate.UltimoDaRodada != null ? PersonagemMapper.ToDto(combate.UltimoDaRodada) : null,
                DataInicio = combate.DataInicio,
                DataFim = combate.DataFim,
                Ativo = combate.Ativo,
                PersonagemAtual = combate.GetPersonagemAtual() != null ? PersonagemMapper.ToDto(combate.GetPersonagemAtual()!) : null
            };
        }

        public static Combate ToEntity(CreateCombateDto dto)
        {
            return new Combate
            {
                Nome = dto.Nome,
                DataInicio = DateTime.Now,
                Ativo = true
            };
        }

        public static void UpdateEntity(Combate entity, UpdateCombateDto dto)
        {
            if (!string.IsNullOrEmpty(dto.Nome))
                entity.Nome = dto.Nome;
            
            if (dto.Ativo.HasValue)
                entity.Ativo = dto.Ativo.Value;
        }
    }
}