using DungeonManager.Core.Entities;
using DungeonManager.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DungeonManager.Infrastructure.Repositories
{
    public class CombateRepository : ICombateRepository
    {
        private readonly DungeonManagerContext _context;

        public CombateRepository(DungeonManagerContext context)
        {
            _context = context;
        }

        public async Task<Combate?> GetByIdAsync(int id)
        {
            return await _context.Combates
                .Include(c => c.Personagens)
                .ThenInclude(p => p.Condicoes)
                .ThenInclude(cond => cond.Efeito)
                .Include(c => c.UltimoDaRodada)
                .FirstOrDefaultAsync(c => c.IdCombate == id);
        }

        public async Task<IEnumerable<Combate>> GetAllAsync()
        {
            return await _context.Combates
                .Include(c => c.Personagens)
                .ThenInclude(p => p.Condicoes)
                .ThenInclude(cond => cond.Efeito)
                .Include(c => c.UltimoDaRodada)
                .ToListAsync();
        }

        public async Task<IEnumerable<Combate>> FindAsync(Expression<Func<Combate, bool>> predicate)
        {
            return await _context.Combates
                .Include(c => c.Personagens)
                .ThenInclude(p => p.Condicoes)
                .ThenInclude(cond => cond.Efeito)
                .Include(c => c.UltimoDaRodada)
                .Where(predicate)
                .ToListAsync();
        }

        public async Task<Combate> AddAsync(Combate entity)
        {
            _context.Combates.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(Combate entity)
        {
            _context.Combates.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var combate = await GetByIdAsync(id);
            if (combate != null)
            {
                _context.Combates.Remove(combate);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Combates.AnyAsync(c => c.IdCombate == id);
        }

        public async Task<IEnumerable<Combate>> GetAtivosAsync()
        {
            return await _context.Combates
                .Include(c => c.Personagens)
                .ThenInclude(p => p.Condicoes)
                .ThenInclude(cond => cond.Efeito)
                .Include(c => c.UltimoDaRodada)
                .Where(c => c.Ativo)
                .ToListAsync();
        }

        public async Task<Combate?> GetAtivoAsync()
        {
            return await _context.Combates
                .Include(c => c.Personagens)
                .ThenInclude(p => p.Condicoes)
                .ThenInclude(cond => cond.Efeito)
                .Include(c => c.UltimoDaRodada)
                .FirstOrDefaultAsync(c => c.Ativo);
        }
    }
}