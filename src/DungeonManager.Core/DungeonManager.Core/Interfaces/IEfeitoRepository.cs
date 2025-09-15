using DungeonManager.Core.Entities;

namespace DungeonManager.Core.Interfaces
{
    public interface IEfeitoRepository : IRepository<Efeito>
    {
        Task<IEnumerable<Efeito>> GetPositivosAsync();
        Task<IEnumerable<Efeito>> GetNegativosAsync();
        Task<IEnumerable<Efeito>> GetContinuosAsync();
    }
}