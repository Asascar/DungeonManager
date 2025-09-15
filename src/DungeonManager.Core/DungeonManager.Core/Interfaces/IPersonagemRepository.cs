using DungeonManager.Core.Entities;

namespace DungeonManager.Core.Interfaces
{
    public interface IPersonagemRepository : IRepository<Personagem>
    {
        Task<IEnumerable<Personagem>> GetPJsAsync();
        Task<IEnumerable<Personagem>> GetPJsAtivosAsync();
        Task<IEnumerable<Personagem>> GetPDMsAsync();
        Task<IEnumerable<Personagem>> GetPDMsAtivosAsync();
        Task<IEnumerable<Personagem>> GetAtivosAsync();
    }
}