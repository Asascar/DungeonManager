using DungeonManager.Core.DTOs;
using DungeonManager.Core.Entities;

namespace DungeonManager.Core.Mappers
{
    public static class CondicaoMapper
    {
        public static CondicaoDto ToDto(Condicao condicao)
        {
            return new CondicaoDto
            {
                IdCondicao = condicao.IdCondicao,
                DuracaoAtual = condicao.DuracaoAtual,
                Valor = condicao.Valor,
                Efeito = EfeitoMapper.ToDto(condicao.Efeito)
            };
        }

        public static Condicao ToEntity(CreateCondicaoDto dto, Efeito efeito)
        {
            return new Condicao
            {
                DuracaoAtual = dto.Duracao,
                Valor = dto.Valor,
                Efeito = efeito
            };
        }
    }
}