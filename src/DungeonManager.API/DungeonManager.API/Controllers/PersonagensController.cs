using DungeonManager.Core.DTOs;
using DungeonManager.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace DungeonManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonagensController : ControllerBase
    {
        private readonly IPersonagemService _personagemService;

        public PersonagensController(IPersonagemService personagemService)
        {
            _personagemService = personagemService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PersonagemDto>>> GetAll()
        {
            var personagens = await _personagemService.GetAllAsync();
            return Ok(personagens);
        }

        [HttpGet("pjs")]
        public async Task<ActionResult<IEnumerable<PersonagemDto>>> GetPJs()
        {
            var personagens = await _personagemService.GetPJsAsync();
            return Ok(personagens);
        }

        [HttpGet("pdms")]
        public async Task<ActionResult<IEnumerable<PersonagemDto>>> GetPDMs()
        {
            var personagens = await _personagemService.GetPDMsAsync();
            return Ok(personagens);
        }

        [HttpGet("ativos")]
        public async Task<ActionResult<IEnumerable<PersonagemDto>>> GetAtivos()
        {
            var personagens = await _personagemService.GetAtivosAsync();
            return Ok(personagens);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PersonagemDto>> GetById(int id)
        {
            var personagem = await _personagemService.GetByIdAsync(id);
            if (personagem == null)
                return NotFound();

            return Ok(personagem);
        }

        [HttpPost]
        public async Task<ActionResult<PersonagemDto>> Create(CreatePersonagemDto dto)
        {
            try
            {
                var personagem = await _personagemService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = personagem.IdPersonagem }, personagem);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PersonagemDto>> Update(int id, UpdatePersonagemDto dto)
        {
            try
            {
                var personagem = await _personagemService.UpdateAsync(id, dto);
                if (personagem == null)
                    return NotFound();

                return Ok(personagem);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _personagemService.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpPatch("{id}/toggle-status")]
        public async Task<ActionResult> ToggleStatus(int id)
        {
            var result = await _personagemService.ToggleStatusAsync(id);
            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpPost("{id}/clone")]
        public async Task<ActionResult<PersonagemDto>> Clone(int id)
        {
            try
            {
                var personagem = await _personagemService.CloneAsync(id);
                return Ok(personagem);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("{id}/condicoes")]
        public async Task<ActionResult<PersonagemDto>> AdicionarCondicao(int id, CreateCondicaoDto dto)
        {
            try
            {
                var personagem = await _personagemService.AdicionarCondicaoAsync(id, dto);
                return Ok(personagem);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}/condicoes/{condicaoId}")]
        public async Task<ActionResult<PersonagemDto>> RemoverCondicao(int id, int condicaoId)
        {
            try
            {
                var personagem = await _personagemService.RemoverCondicaoAsync(id, condicaoId);
                return Ok(personagem);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}/hp")]
        public async Task<ActionResult<PersonagemDto>> AtualizarHP(int id, [FromBody] int novoHp)
        {
            try
            {
                var personagem = await _personagemService.AtualizarHPAsync(id, novoHp);
                return Ok(personagem);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}/ca")]
        public async Task<ActionResult<PersonagemDto>> AtualizarCA(int id, [FromBody] int novaCA)
        {
            try
            {
                var personagem = await _personagemService.AtualizarCAAsync(id, novaCA);
                return Ok(personagem);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}