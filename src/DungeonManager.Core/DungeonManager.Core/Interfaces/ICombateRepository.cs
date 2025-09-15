using DungeonManager.Core.Entities;

namespace DungeonManager.Core.Interfaces
{
    public interface ICombateRepository : IRepository<Combate>
    {
        Task<IEnumerable<Combate>> GetAtivosAsync();
        Task<Combate?> GetAtivoAsync();
    }
}