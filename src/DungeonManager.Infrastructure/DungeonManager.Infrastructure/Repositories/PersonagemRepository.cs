using DungeonManager.Core.Entities;
using DungeonManager.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DungeonManager.Infrastructure.Repositories
{
    public class PersonagemRepository : IPersonagemRepository
    {
        private readonly DungeonManagerContext _context;

        public PersonagemRepository(DungeonManagerContext context)
        {
            _context = context;
        }

        public async Task<Personagem?> GetByIdAsync(int id)
        {
            return await _context.Personagens
                .Include(p => p.Condicoes)
                .ThenInclude(c => c.Efeito)
                .FirstOrDefaultAsync(p => p.IdPersonagem == id);
        }

        public async Task<IEnumerable<Personagem>> GetAllAsync()
        {
            return await _context.Personagens
                .Include(p => p.Condicoes)
                .ThenInclude(c => c.Efeito)
                .ToListAsync();
        }

        public async Task<IEnumerable<Personagem>> FindAsync(Expression<Func<Personagem, bool>> predicate)
        {
            return await _context.Personagens
                .Include(p => p.Condicoes)
                .ThenInclude(c => c.Efeito)
                .Where(predicate)
                .ToListAsync();
        }

        public async Task<Personagem> AddAsync(Personagem entity)
        {
            _context.Personagens.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(Personagem entity)
        {
            _context.Personagens.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var personagem = await GetByIdAsync(id);
            if (personagem != null)
            {
                _context.Personagens.Remove(personagem);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Personagens.AnyAsync(p => p.IdPersonagem == id);
        }

        public async Task<IEnumerable<Personagem>> GetPJsAsync()
        {
            return await _context.Personagens
                .Include(p => p.Condicoes)
                .ThenInclude(c => c.Efeito)
                .Where(p => p.IsPJ)
                .ToListAsync();
        }

        public async Task<IEnumerable<Personagem>> GetPJsAtivosAsync()
        {
            return await _context.Personagens
                .Include(p => p.Condicoes)
                .ThenInclude(c => c.Efeito)
                .Where(p => p.IsPJ && p.Status)
                .ToListAsync();
        }

        public async Task<IEnumerable<Personagem>> GetPDMsAsync()
        {
            return await _context.Personagens
                .Include(p => p.Condicoes)
                .ThenInclude(c => c.Efeito)
                .Where(p => !p.IsPJ)
                .ToListAsync();
        }

        public async Task<IEnumerable<Personagem>> GetPDMsAtivosAsync()
        {
            return await _context.Personagens
                .Include(p => p.Condicoes)
                .ThenInclude(c => c.Efeito)
                .Where(p => !p.IsPJ && p.Status)
                .ToListAsync();
        }

        public async Task<IEnumerable<Personagem>> GetAtivosAsync()
        {
            return await _context.Personagens
                .Include(p => p.Condicoes)
                .ThenInclude(c => c.Efeito)
                .Where(p => p.Status)
                .ToListAsync();
        }
    }
}