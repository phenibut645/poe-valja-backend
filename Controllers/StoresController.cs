using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using poe_valja.Data;
using poe_valja.DTOs;
using poe_valja.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace poe_valja.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StoresController : ControllerBase
    {
        private readonly AppDbContext _db;
        public StoresController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var stores = await _db.Stores.Include(s => s.Chain).ToListAsync();
            var dto = stores.Select(s => new StoreDto
            {
                Id = s.Id,
                Name = s.Name,
                ChainName = s.Chain?.Name ?? "",
                ChainId = s.ChainId.Value,
                OpenTime = s.OpenTime.ToString(@"hh\:mm"),
                CloseTime = s.CloseTime.ToString(@"hh\:mm"),
                Visits = s.Visits
            });
            return Ok(dto);
        }

        // ✅ POST: api/stores
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Store model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _db.Stores.Add(model);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var store = await _db.Stores.Include(s => s.Chain)
                                        .FirstOrDefaultAsync(s => s.Id == id);
            if (store == null) return NotFound();

            return Ok(new StoreDto
            {
                Id = store.Id,
                Name = store.Name,
                ChainId = store.ChainId.Value,
                ChainName = store.Chain?.Name ?? "",
                OpenTime = store.OpenTime.ToString(@"hh\:mm"),
                CloseTime = store.CloseTime.ToString(@"hh\:mm"),
                Visits = store.Visits
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Store model)
        {
            if (id != model.Id) return BadRequest("Id mismatch");

            var existing = await _db.Stores.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Name = model.Name;
            existing.OpenTime = model.OpenTime;
            existing.CloseTime = model.CloseTime;
            existing.ChainId = model.ChainId;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var store = await _db.Stores.FindAsync(id);
            if (store == null) return NotFound();

            _db.Stores.Remove(store);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("open")]
        public async Task<IActionResult> GetOpenAt([FromQuery] string time)
        {
            if (!TimeSpan.TryParse(time, out var ts))
                return BadRequest("Invalid time format. Use HH:mm or HH:mm:ss");

            var stores = await _db.Stores.Include(s => s.Chain).ToListAsync();
            var open = stores.Where(s => s.IsOpenAt(ts)).Select(s => new StoreDto
            {
                Id = s.Id,
                Name = s.Name,
                ChainName = s.Chain?.Name ?? "",
                OpenTime = s.OpenTime.ToString(@"hh\:mm"),
                CloseTime = s.CloseTime.ToString(@"hh\:mm"),
                Visits = s.Visits
            });
            return Ok(open);
        }

        [HttpPost("{id}/visit")]
        public async Task<IActionResult> Visit(int id)
        {
            var s = await _db.Stores.FindAsync(id);
            if (s == null) return NotFound();
            s.Visit();
            await _db.SaveChangesAsync();
            return Ok(new { s.Id, s.Visits });
        }

        [HttpPost("visit-batch")]
        public async Task<IActionResult> VisitBatch([FromQuery] string time)
        {
            if (!TimeSpan.TryParse(time, out var ts))
                return BadRequest("Invalid time format. Use HH:mm");

            var stores = await _db.Stores.ToListAsync();
            var openStores = stores.Where(s => s.IsOpenAt(ts)).ToList();
            foreach (var s in openStores) s.Visit();
            await _db.SaveChangesAsync();
            return Ok(new { visitedCount = openStores.Count });
        }

        [HttpGet("visits")]
        public async Task<IActionResult> VisitsPerStore()
        {
            var list = await _db.Stores.Select(s => new VisitReportDto
            {
                Id = s.Id,
                Name = s.Name,
                Visits = s.Visits
            }).ToListAsync();
            return Ok(list);
        }
    }
}
