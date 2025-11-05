using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using poe_valja.Data;
using poe_valja.DTOs;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace poe_valja.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChainsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ChainsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var chains = await _db.Chains.Include(c => c.Stores).ToListAsync();
            var result = chains.Select(c => new {
                c.Id,
                c.Name,
                Stores = c.Stores.Select(s => new { s.Id, s.Name, s.Visits }),
                TotalVisits = c.Stores.Sum(s => s.Visits)
            });
            return Ok(result);
        }

        [HttpGet("visits")]
        public async Task<IActionResult> VisitsPerChain()
        {
            var list = await _db.Chains
                .Include(c => c.Stores)
                .Select(c => new {
                    c.Id,
                    c.Name,
                    Visits = c.Stores.Sum(s => s.Visits)
                }).ToListAsync();

            return Ok(list);
        }
    }
}
