using DungeonManager.Core.DTOs;

namespace DungeonManager.Core.Services
{
    public interface IEfeitoService
    {
        Task<IEnumerable<EfeitoDto>> GetAllAsync();
        Task<EfeitoDto?> GetByIdAsync(int id);
        Task<EfeitoDto> CreateAsync(CreateEfeitoDto dto);
        Task<EfeitoDto?> UpdateAsync(int id, CreateEfeitoDto dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<EfeitoDto>> GetPositivosAsync();
        Task<IEnumerable<EfeitoDto>> GetNegativosAsync();
        Task<IEnumerable<EfeitoDto>> GetContinuosAsync();
    }
}