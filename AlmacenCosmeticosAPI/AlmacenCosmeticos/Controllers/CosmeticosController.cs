using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AlmacenCosmeticos.Data;
using AlmacenCosmeticos.Models;

namespace AlmacenCosmeticos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Exige un Token JWT válido para entrar a cualquier ruta de este controlador
    public class CosmeticosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CosmeticosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/cosmeticos (Accesible para ADMIN y USUARIO)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cosmetico>>> GetCosmeticos()
        {
            return await _context.Cosmeticos.ToListAsync();
        }

        // POST: api/cosmeticos (Solo ADMIN puede agregar productos)
        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<Cosmetico>> CrearCosmetico([FromBody] Cosmetico cosmetico)
        {
            _context.Cosmeticos.Add(cosmetico);
            await _context.SaveChangesAsync();
            return Ok(cosmetico);
        }

        // PUT: api/cosmeticos/5 (Solo ADMIN puede editar precio o stock)
        [HttpPut("{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> ActualizarCosmetico(int id, [FromBody] Cosmetico cosmetico)
        {
            if (id != cosmetico.Id) return BadRequest();

            _context.Entry(cosmetico).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Producto actualizado." });
        }

        // DELETE: api/cosmeticos/5 (Solo ADMIN puede eliminar)
        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> EliminarCosmetico(int id)
        {
            var item = await _context.Cosmeticos.FindAsync(id);
            if (item == null) return NotFound();

            _context.Cosmeticos.Remove(item);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Producto eliminado." });
        }
    }
}