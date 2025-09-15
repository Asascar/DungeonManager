using DungeonManager.Core.DTOs;
using DungeonManager.Core.Entities;
using DungeonManager.Core.Interfaces;
using DungeonManager.Core.Mappers;
using DungeonManager.Core.Services;

namespace DungeonManager.Infrastructure.Services
{
    public class PersonagemService : IPersonagemService
    {
        private readonly IPersonagemRepository _personagemRepository;
        private readonly IEfeitoRepository _efeitoRepository;

        public PersonagemService(IPersonagemRepository personagemRepository, IEfeitoRepository efeitoRepository)
        {
            _personagemRepository = personagemRepository;
            _efeitoRepository = efeitoRepository;
        }

        public async Task<IEnumerable<PersonagemDto>> GetAllAsync()
        {
            var personagens = await _personagemRepository.GetAllAsync();
            return personagens.Select(PersonagemMapper.ToDto);
        }

        public async Task<IEnumerable<PersonagemDto>> GetPJsAsync()
        {
            var personagens = await _personagemRepository.GetPJsAsync();
            return personagens.Select(PersonagemMapper.ToDto);
        }

        public async Task<IEnumerable<PersonagemDto>> GetPDMsAsync()
        {
            var personagens = await _personagemRepository.GetPDMsAsync();
            return personagens.Select(PersonagemMapper.ToDto);
        }

        public async Task<IEnumerable<PersonagemDto>> GetAtivosAsync()
        {
            var personagens = await _personagemRepository.GetAtivosAsync();
            return personagens.Select(PersonagemMapper.ToDto);
        }

        public async Task<PersonagemDto?> GetByIdAsync(int id)
        {
            var personagem = await _personagemRepository.GetByIdAsync(id);
            return personagem != null ? PersonagemMapper.ToDto(personagem) : null;
        }

        public async Task<PersonagemDto> CreateAsync(CreatePersonagemDto dto)
        {
            var personagem = PersonagemMapper.ToEntity(dto);
            var createdPersonagem = await _personagemRepository.AddAsync(personagem);
            return PersonagemMapper.ToDto(createdPersonagem);
        }

        public async Task<PersonagemDto?> UpdateAsync(int id, UpdatePersonagemDto dto)
        {
            var personagem = await _personagemRepository.GetByIdAsync(id);
            if (personagem == null) return null;

            PersonagemMapper.UpdateEntity(personagem, dto);
            await _personagemRepository.UpdateAsync(personagem);
            return PersonagemMapper.ToDto(personagem);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (!await _personagemRepository.ExistsAsync(id))
                return false;

            await _personagemRepository.DeleteAsync(id);
            return true;
        }

        public async Task<bool> ToggleStatusAsync(int id)
        {
            var personagem = await _personagemRepository.GetByIdAsync(id);
            if (personagem == null) return false;

            personagem.ChangeStatus();
            await _personagemRepository.UpdateAsync(personagem);
            return true;
        }

        public async Task<PersonagemDto> CloneAsync(int id)
        {
            var personagem = await _personagemRepository.GetByIdAsync(id);
            if (personagem == null)
                throw new ArgumentException("Personagem não encontrado");

            var clone = personagem.Clone();
            var clonedPersonagem = await _personagemRepository.AddAsync(clone);
            return PersonagemMapper.ToDto(clonedPersonagem);
        }

        public async Task<PersonagemDto> AdicionarCondicaoAsync(int personagemId, CreateCondicaoDto condicaoDto)
        {
            var personagem = await _personagemRepository.GetByIdAsync(personagemId);
            if (personagem == null)
                throw new ArgumentException("Personagem não encontrado");

            var efeito = await _efeitoRepository.GetByIdAsync(condicaoDto.EfeitoId);
            if (efeito == null)
                throw new ArgumentException("Efeito não encontrado");

            var condicao = CondicaoMapper.ToEntity(condicaoDto, efeito);
            personagem.AddCondicao(condicao);
            await _personagemRepository.UpdateAsync(personagem);

            return PersonagemMapper.ToDto(personagem);
        }

        public async Task<PersonagemDto> RemoverCondicaoAsync(int personagemId, int condicaoId)
        {
            var personagem = await _personagemRepository.GetByIdAsync(personagemId);
            if (personagem == null)
                throw new ArgumentException("Personagem não encontrado");

            var condicao = personagem.Condicoes.FirstOrDefault(c => c.IdCondicao == condicaoId);
            if (condicao == null)
                throw new ArgumentException("Condição não encontrada");

            personagem.RemoveCondicao(condicao);
            await _personagemRepository.UpdateAsync(personagem);

            return PersonagemMapper.ToDto(personagem);
        }

        public async Task<PersonagemDto> AtualizarHPAsync(int id, int novoHp)
        {
            var personagem = await _personagemRepository.GetByIdAsync(id);
            if (personagem == null)
                throw new ArgumentException("Personagem não encontrado");

            personagem.HpAtual = Math.Max(0, Math.Min(novoHp, personagem.HpMaximo));
            await _personagemRepository.UpdateAsync(personagem);

            return PersonagemMapper.ToDto(personagem);
        }

        public async Task<PersonagemDto> AtualizarCAAsync(int id, int novaCA)
        {
            var personagem = await _personagemRepository.GetByIdAsync(id);
            if (personagem == null)
                throw new ArgumentException("Personagem não encontrado");

            personagem.CA = novaCA;
            await _personagemRepository.UpdateAsync(personagem);

            return PersonagemMapper.ToDto(personagem);
        }
    }
}