using Aplication.DTOs;
using Aplication.UseCases;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonaController : ControllerBase
    {
        private readonly IPersona _persona;
        private readonly IMapper _mapper;
        private readonly CrearPersona _crearPersona;

        public PersonaController(IPersona persona, IMapper mapper, CrearPersona crearPersona)
        {
            _persona = persona;
            _mapper = mapper;
            _crearPersona = crearPersona;
        }

        // GET: api/persona
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var personas = await _persona.All();
            if (personas == null || !personas.Any())
            {
                return NotFound(new { mensaje = "No se encontraron personas." });
            }
            var personasDto = _mapper.Map<IEnumerable<PersonaDTOs>>(personas);
            return Ok(personasDto);
        }

        // GET: api/persona/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var persona = await _persona.ObtenerId(id);
            if (persona == null)
            {
                return NotFound(new { mensaje = "Persona no encontrada." });
            }
            var personaDto = _mapper.Map<PersonaDTOs>(persona);
            return Ok(personaDto);
        }

        // POST: api/persona
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PersonaDTOs personaDto)
        {
            try
            {
                // Mapear DTO a entidad
                var persona = _mapper.Map<Persona>(personaDto);

                // Ejecutar caso de uso
                await _crearPersona.EjecutarAsync(persona);

                // Retornar resultado
                return CreatedAtAction(nameof(GetById), new { id = persona.Id }, personaDto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}