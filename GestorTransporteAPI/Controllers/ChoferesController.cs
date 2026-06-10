using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestorTransporteAPI.Context;
using GestorTransporteAPI.Models;
using GestorTransporteAPI.DTOs;

namespace GestorTransporteAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChoferesController : ControllerBase
    {
        private readonly TransporteContext _context;

        public ChoferesController(TransporteContext context)
        {
            _context = context;
        }

        // GET: api/Choferes (Leer todos)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Chofer>>> GetChoferes()
        {
            return await _context.Choferes.ToListAsync();
        }

        // POST: api/Choferes (Crear uno nuevo)
        [HttpPost]
        public async Task<ActionResult<Chofer>> PostChofer(ChoferDTO choferDto)
        {
            var chofer = new Chofer
            {
                Nombre = choferDto.Nombre,
                Licencia = choferDto.Licencia
            };

            _context.Choferes.Add(chofer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetChoferes), new { id = chofer.Id }, chofer);
        }

        // PUT: api/Choferes/5 (Actualizar uno existente)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutChofer(int id, ChoferDTO choferDto)
        {
            var chofer = await _context.Choferes.FindAsync(id);
            if (chofer == null) return NotFound();

            chofer.Nombre = choferDto.Nombre;
            chofer.Licencia = choferDto.Licencia;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Choferes/5 (Eliminar)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteChofer(int id)
        {
            var chofer = await _context.Choferes.FindAsync(id);
            if (chofer == null) return NotFound();

            _context.Choferes.Remove(chofer);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}