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
    public class VendedorController : ControllerBase
    {
        private readonly IVendedor _vendedor;
        private readonly IMapper _mapper;
        private readonly CrearVendedor _crearVendedor;

        public VendedorController(IVendedor vendedor, IMapper mapper, CrearVendedor crearVendedor)
        {
            _vendedor = vendedor;
            _mapper = mapper;
            _crearVendedor = crearVendedor;
        }

        // GET: api/vendedor
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var vendedores = await _vendedor.All();
            if (vendedores == null || !vendedores.Any())
            {
                return NotFound(new { mensaje = "No se encontraron vendedores." });
            }
            var vendedoresDto = _mapper.Map<IEnumerable<VendedorDTOs>>(vendedores);
            return Ok(vendedoresDto);
        }

        // GET: api/vendedor/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var vendedor = await _vendedor.ObtenerId(id);
            if (vendedor == null)
            {
                return NotFound(new { mensaje = "Vendedor no encontrado." });
            }
            var vendedorDto = _mapper.Map<VendedorDTOs>(vendedor);
            return Ok(vendedorDto);
        }

        // POST: api/vendedor
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VendedorDTOs vendedorDto)
        {
            try
            {
                // Mapear DTO a entidad
                var vendedor = _mapper.Map<Vendedor>(vendedorDto);

                // Ejecutar caso de uso
                await _crearVendedor.EjecutarAsync(vendedor);

                // Retornar resultado
                return CreatedAtAction(nameof(GetById), new { id = vendedor.Id }, vendedorDto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}