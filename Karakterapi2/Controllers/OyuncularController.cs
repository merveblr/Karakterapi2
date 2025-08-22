using Karakterapi2.Data;
using Karakterapi2.DTOs;
using Karakterapi2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Karakterapi2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OyuncularController : ControllerBase
    {
        private readonly AppDbContext _db;

        public OyuncularController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OyuncuDto>>> GetAll()
        {
            var list = await _db.Oyuncular
                .Select(o => new OyuncuDto
                {
                    Id = o.Id,
                    Ad = o.Ad,
                    Rol = o.Rol,
                    Film = o.Film,
                    OlusturulmaTarihi = o.OlusturulmaTarihi
                })
                .ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OyuncuDto>> Get(int id)
        {
            var o = await _db.Oyuncular.FindAsync(id);
            if (o == null) return NotFound();
            return Ok(new OyuncuDto
            {
                Id = o.Id,
                Ad = o.Ad,
                Rol = o.Rol,
                Film = o.Film,
                OlusturulmaTarihi = o.OlusturulmaTarihi
            });
        }

        [HttpPost]
        public async Task<ActionResult<OyuncuDto>> Create(OyuncuCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var entity = new Oyuncu
            {
                Ad = dto.Ad,
                Rol = dto.Rol,
                Film = dto.Film
            };
            _db.Oyuncular.Add(entity);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = entity.Id }, new OyuncuDto
            {
                Id = entity.Id,
                Ad = entity.Ad,
                Rol = entity.Rol,
                Film = entity.Film,
                OlusturulmaTarihi = entity.OlusturulmaTarihi
            });
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<OyuncuDto>> Update(int id, OyuncuCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            
            var entity = await _db.Oyuncular.FindAsync(id);
            if (entity == null) return NotFound();
            
            entity.Ad = dto.Ad;
            entity.Rol = dto.Rol;
            entity.Film = dto.Film;
            
            await _db.SaveChangesAsync();
            
            return Ok(new OyuncuDto
            {
                Id = entity.Id,
                Ad = entity.Ad,
                Rol = entity.Rol,
                Film = entity.Film,
                OlusturulmaTarihi = entity.OlusturulmaTarihi
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Oyuncular.FindAsync(id);
            if (entity == null) return NotFound();
            _db.Oyuncular.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
