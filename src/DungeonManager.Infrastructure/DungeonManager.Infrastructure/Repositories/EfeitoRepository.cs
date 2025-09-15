using DungeonManager.Core.Entities;
using DungeonManager.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DungeonManager.Infrastructure.Repositories
{
    public class EfeitoRepository : IEfeitoRepository
    {
        private readonly DungeonManagerContext _context;

        public EfeitoRepository(DungeonManagerContext context)
        {
            _context = context;
        }

        public async Task<Efeito?> GetByIdAsync(int id)
        {
            return await _context.Efeitos.FindAsync(id);
        }

        public async Task<IEnumerable<Efeito>> GetAllAsync()
        {
            return await _context.Efeitos.ToListAsync();
        }

        public async Task<IEnumerable<Efeito>> FindAsync(Expression<Func<Efeito, bool>> predicate)
        {
            return await _context.Efeitos.Where(predicate).ToListAsync();
        }

        public async Task<Efeito> AddAsync(Efeito entity)
        {
            _context.Efeitos.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(Efeito entity)
        {
            _context.Efeitos.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var efeito = await GetByIdAsync(id);
            if (efeito != null)
            {
                _context.Efeitos.Remove(efeito);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Efeitos.AnyAsync(e => e.IdEfeito == id);
        }

        public async Task<IEnumerable<Efeito>> GetPositivosAsync()
        {
            return await _context.Efeitos.Where(e => e.IsPositivo).ToListAsync();
        }

        public async Task<IEnumerable<Efeito>> GetNegativosAsync()
        {
            return await _context.Efeitos.Where(e => !e.IsPositivo).ToListAsync();
        }

        public async Task<IEnumerable<Efeito>> GetContinuosAsync()
        {
            return await _context.Efeitos.Where(e => e.IsContinuo).ToListAsync();
        }
    }
}