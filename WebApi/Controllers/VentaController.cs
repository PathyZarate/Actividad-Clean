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
    public class VentaController : ControllerBase
    {
        private readonly IVenta _venta;
        private readonly IMapper _mapper;
        private readonly CrearVenta _crearVenta;

        public VentaController(IVenta venta, IMapper mapper, CrearVenta crearVenta)
        {
            _venta = venta;
            _mapper = mapper;
            _crearVenta = crearVenta;
        }

        // GET: api/venta
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var ventas = await _venta.All();
            if (ventas == null || !ventas.Any())
            {
                return NotFound(new { mensaje = "No se encontraron ventas." });
            }
            var ventasDto = _mapper.Map<IEnumerable<VentaDTOs>>(ventas);
            return Ok(ventasDto);
        }

        // GET: api/venta/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var venta = await _venta.ObtenerId(id);
            if (venta == null)
            {
                return NotFound(new { mensaje = "Venta no encontrada." });
            }
            var ventaDto = _mapper.Map<VentaDTOs>(venta);
            return Ok(ventaDto);
        }

        // POST: api/venta
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VentaDTOs ventaDto)
        {
            try
            {
                // Mapear DTO a entidad
                var venta = _mapper.Map<Venta>(ventaDto);

                // Ejecutar caso de uso
                await _crearVenta.EjecutarAsync(venta);

                // Retornar resultado
                return CreatedAtAction(nameof(GetById), new { id = venta.Id }, ventaDto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}