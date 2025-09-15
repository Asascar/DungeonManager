using DungeonManager.Core.DTOs;
using DungeonManager.Core.Entities;

namespace DungeonManager.Core.Mappers
{
    public static class EfeitoMapper
    {
        public static EfeitoDto ToDto(Efeito efeito)
        {
            return new EfeitoDto
            {
                IdEfeito = efeito.IdEfeito,
                FilePath = efeito.FilePath,
                Nome = efeito.Nome,
                DuracaoPadrao = efeito.DuracaoPadrao,
                IsPositivo = efeito.IsPositivo,
                AtributoAfetado = efeito.AtributoAfetado,
                IsContinuo = efeito.IsContinuo
            };
        }

        public static Efeito ToEntity(CreateEfeitoDto dto)
        {
            return new Efeito
            {
                Nome = dto.Nome,
                DuracaoPadrao = dto.DuracaoPadrao,
                IsPositivo = dto.IsPositivo,
                AtributoAfetado = dto.AtributoAfetado,
                IsContinuo = dto.IsContinuo
            };
        }
    }
}