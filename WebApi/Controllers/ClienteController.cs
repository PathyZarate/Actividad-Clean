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
    public class ClienteController : ControllerBase
    {
        private readonly ICliente _cliente;
        private readonly IMapper _mapper;
        private readonly CrearCliente _crearCliente;

        public ClienteController(ICliente cliente, IMapper mapper, CrearCliente crearCliente)
        {
            _cliente = cliente;
            _mapper = mapper;
            _crearCliente = crearCliente;
        }

        // GET: api/cliente
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clientes = await _cliente.All();
            if (clientes == null || !clientes.Any())
            {
                return NotFound(new { mensaje = "No se encontraron clientes." });
            }
            var clientesDto = _mapper.Map<IEnumerable<ClienteDTOs>>(clientes);
            return Ok(clientesDto);
        }

        // GET: api/cliente/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cliente = await _cliente.ObtenerId(id);
            if (cliente == null)
            {
                return NotFound(new { mensaje = "Cliente no encontrado." });
            }
            var clienteDto = _mapper.Map<ClienteDTOs>(cliente);
            return Ok(clienteDto);
        }

        // POST: api/cliente
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ClienteDTOs clienteDto)
        {
            try
            {
                // Mapear DTO a entidad
                var cliente = _mapper.Map<Cliente>(clienteDto);

                // Ejecutar caso de uso
                await _crearCliente.EjecutarAsync(cliente);

                // Retornar resultado
                return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, clienteDto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}