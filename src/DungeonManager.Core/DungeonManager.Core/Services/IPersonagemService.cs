using DungeonManager.Core.DTOs;
using DungeonManager.Core.Entities;

namespace DungeonManager.Core.Services
{
    public interface IPersonagemService
    {
        Task<IEnumerable<PersonagemDto>> GetAllAsync();
        Task<IEnumerable<PersonagemDto>> GetPJsAsync();
        Task<IEnumerable<PersonagemDto>> GetPDMsAsync();
        Task<IEnumerable<PersonagemDto>> GetAtivosAsync();
        Task<PersonagemDto?> GetByIdAsync(int id);
        Task<PersonagemDto> CreateAsync(CreatePersonagemDto dto);
        Task<PersonagemDto?> UpdateAsync(int id, UpdatePersonagemDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleStatusAsync(int id);
        Task<PersonagemDto> CloneAsync(int id);
        Task<PersonagemDto> AdicionarCondicaoAsync(int personagemId, CreateCondicaoDto condicaoDto);
        Task<PersonagemDto> RemoverCondicaoAsync(int personagemId, int condicaoId);
        Task<PersonagemDto> AtualizarHPAsync(int id, int novoHp);
        Task<PersonagemDto> AtualizarCAAsync(int id, int novaCA);
    }
}