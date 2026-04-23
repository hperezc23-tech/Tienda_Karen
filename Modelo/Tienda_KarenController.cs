using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Tienda_Karen.Modelo;

namespace Tienda_Karen.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Tienda_KarenController : ControllerBase
    {
        private readonly AppDbContext _context;

        public Tienda_KarenController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Tienda_Karen (Obtener todos los registros de Tienda_Karen)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TiendaKaren>>> GetTienda_Karen()
        {
            return await _context.Tienda_Karen.ToListAsync();
        }

        // GET: api/Tienda_Karen/5 (Obtener registro por ID)
        [HttpGet("{id}")]
        public async Task<ActionResult<TiendaKaren>> GetTienda_Karen(int id)
        {
            var tienda_Karen = await _context.Tienda_Karen.FindAsync(id);
            if (tienda_Karen == null) return NotFound();
            return tienda_Karen;
        }

        // POST: api/Tienda_Karen (Registrar nuevo registro de Tienda_Karen)
        [HttpPost]
        public async Task<ActionResult<TiendaKaren>> PostTienda_Karen(TiendaKaren tienda_Karen)
        {
            _context.Tienda_Karen.Add(tienda_Karen);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTienda_Karen), new { id = tienda_Karen.Id }, tienda_Karen);
        }

        // PUT: api/Tienda_Karen/5 (Actualizar registro por ID)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTienda_Karen(int id, TiendaKaren tienda_Karen)
        {
            if (id != tienda_Karen.Id) return BadRequest();
            _context.Entry(tienda_Karen).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Tienda_Karen/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTienda_Karen(int id)
        {
            var tienda_Karen = await _context.Tienda_Karen.FindAsync(id);
            if (tienda_Karen == null) return NotFound();

            _context.Tienda_Karen.Remove(tienda_Karen);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
