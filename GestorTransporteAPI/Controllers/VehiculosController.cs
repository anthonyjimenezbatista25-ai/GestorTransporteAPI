using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestorTransporteAPI.Context;
using GestorTransporteAPI.Models;
using GestorTransporteAPI.DTOs;

namespace GestorTransporteAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehiculosController : ControllerBase
    {
        private readonly TransporteContext _context;

        public VehiculosController(TransporteContext context)
        {
            _context = context;
        }

        // GET: api/Vehiculos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Vehiculo>>> GetVehiculos()
        {
            // El Include me permite traer la información del chofer asignado
            return await _context.Vehiculos.Include(v => v.Chofer).ToListAsync();
        }

        // POST: api/Vehiculos
        [HttpPost]
        public async Task<ActionResult<Vehiculo>> PostVehiculo(VehiculoDTO vehiculoDto)
        {
            var vehiculo = new Vehiculo
            {
                Marca = vehiculoDto.Marca,
                Placa = vehiculoDto.Placa,
                ChoferId = vehiculoDto.ChoferId
            };

            _context.Vehiculos.Add(vehiculo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetVehiculos), new { id = vehiculo.Id }, vehiculo);
        }

        // PUT: api/Vehiculos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutVehiculo(int id, VehiculoDTO vehiculoDto)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(id);
            if (vehiculo == null) return NotFound();

            vehiculo.Marca = vehiculoDto.Marca;
            vehiculo.Placa = vehiculoDto.Placa;
            vehiculo.ChoferId = vehiculoDto.ChoferId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Vehiculos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVehiculo(int id)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(id);
            if (vehiculo == null) return NotFound();

            _context.Vehiculos.Remove(vehiculo);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}