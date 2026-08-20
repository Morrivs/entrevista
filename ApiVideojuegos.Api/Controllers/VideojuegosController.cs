using ApiVideojuegos.Application.DTOs;
using ApiVideojuegos.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiVideojuegos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideojuegosController : ControllerBase
    {
        private readonly IVideojuegoService _service;

        public VideojuegosController(IVideojuegoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VideojuegoReadDto>>> GetAll()
        {
            try
            {
                var juegos = await _service.GetAllAsync();
                return Ok(juegos);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor." });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<VideojuegoReadDto>> GetById(int id)
        {
            try
            {
                var juego = await _service.GetByIdAsync(id);
                if (juego == null)
                    return NotFound(new { mensaje = $"No se encontró el videojuego con ID {id}." });

                return Ok(juego);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor." });
            }
        }

        [HttpPost]
        public async Task<ActionResult<VideojuegoReadDto>> Create(CreateVideojuegoDto dto)
        {
            try
            {
                var creado = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateVideojuegoDto dto)
        {
            try
            {
                var actualizado = await _service.UpdateAsync(id, dto);
                if (!actualizado)
                    return NotFound(new { mensaje = $"No se encontró el videojuego con ID {id} para actualizar." });

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _service.DeleteAsync(id);
                if (!eliminado)
                    return NotFound(new { mensaje = $"No se encontró el videojuego con ID {id} para eliminar." });

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor." });
            }
        }
    }
}
