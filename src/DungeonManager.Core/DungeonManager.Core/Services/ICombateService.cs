using DungeonManager.Core.DTOs;
using DungeonManager.Core.Entities;

namespace DungeonManager.Core.Services
{
    public interface ICombateService
    {
        Task<IEnumerable<CombateDto>> GetAllAsync();
        Task<CombateDto?> GetByIdAsync(int id);
        Task<CombateDto?> GetAtivoAsync();
        Task<CombateDto> CreateAsync(CreateCombateDto dto);
        Task<CombateDto?> UpdateAsync(int id, UpdateCombateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<CombateDto> IniciarCombateAsync(int id);
        Task<CombateDto> FinalizarCombateAsync(int id);
        Task<CombateDto> AdicionarPersonagemAsync(int combateId, int personagemId, int quantidade = 1);
        Task<CombateDto> RemoverPersonagemAsync(int combateId, int personagemId);
        Task<CombateDto> AvancarTurnoAsync(int id);
        Task<CombateDto> AvancarRodadaAsync(int id);
        Task<CombateDto> SubirPersonagemAsync(int combateId, int personagemIndex);
        Task<CombateDto> DescerPersonagemAsync(int combateId, int personagemIndex);
        Task<CombateDto> DefinirIniciativaAsync(int combateId, int personagemId, int iniciativa);
        Task<CombateDto> AdicionarCondicaoAsync(int combateId, int personagemId, CreateCondicaoDto condicaoDto);
        Task<CombateDto> RemoverCondicaoAsync(int combateId, int personagemId, int condicaoId);
    }
}