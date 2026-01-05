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
    public class SerieController : ControllerBase
    {
        private readonly ISerie _serie;
        private readonly IMapper _mapper;
        private readonly CrearSerie _crearSerie;

        public SerieController(ISerie serie, IMapper mapper, CrearSerie crearSerie)
        {
            _serie = serie;
            _mapper = mapper;
            _crearSerie = crearSerie;
        }

        // GET: api/serie
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var series = await _serie.All();
            if (series == null || !series.Any())
            {
                return NotFound(new { mensaje = "No se encontraron series." });
            }
            var seriesDto = _mapper.Map<IEnumerable<SerieDTOs>>(series);
            return Ok(seriesDto);
        }

        // GET: api/serie/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var serie = await _serie.ObtenerId(id);
            if (serie == null)
            {
                return NotFound(new { mensaje = "Serie no encontrada." });
            }
            var serieDto = _mapper.Map<SerieDTOs>(serie);
            return Ok(serieDto);
        }

        // POST: api/serie
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SerieDTOs serieDto)
        {
            try
            {
                // Mapear DTO a entidad
                var serie = _mapper.Map<Serie>(serieDto);

                // Ejecutar caso de uso
                await _crearSerie.EjecutarAsync(serie);

                // Retornar resultado
                return CreatedAtAction(nameof(GetById), new { id = serie.Id }, serieDto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}