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
    public class ProductoController : ControllerBase
    {
        private readonly IProducto _producto;
        private readonly IMapper _mapper;
        private readonly CrearProducto _crearProducto;

        public ProductoController(IProducto producto, IMapper mapper, CrearProducto crearProducto)
        {
            _producto = producto;
            _mapper = mapper;
            _crearProducto = crearProducto;
        }

        // GET: api/producto
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var productos = await _producto.All();
            if (productos == null || !productos.Any())
            {
                return NotFound(new { mensaje = "No se encontraron productos." });
            }
            var productosDto = _mapper.Map<IEnumerable<ProductoDTOs>>(productos);
            return Ok(productosDto);
        }

        // GET: api/producto/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var producto = await _producto.ObtenerId(id);
            if (producto == null)
            {
                return NotFound(new { mensaje = "Producto no encontrado." });
            }
            var productoDto = _mapper.Map<ProductoDTOs>(producto);
            return Ok(productoDto);
        }

        // POST: api/producto
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductoDTOs productoDto)
        {
            try
            {
                // Mapear DTO a entidad
                var producto = _mapper.Map<Producto>(productoDto);

                // Ejecutar caso de uso
                await _crearProducto.EjecutarAsync(producto);

                // Retornar resultado
                return CreatedAtAction(nameof(GetById), new { id = producto.Id }, productoDto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}