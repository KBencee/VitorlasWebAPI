using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VitorlasWebAPI.Data;
using VitorlasWebAPI.Models;

namespace VitorlasWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HajoController : Controller
    {
        private readonly HajoDbContext _context;
        public HajoController(HajoDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetHajok()
        {
            var hajok = await _context.Hajok.ToListAsync();
            return Ok(hajok);
        }

        [HttpGet("Kalózhajók")]
        public async Task<IActionResult> GetKalozHajok()
        {
            var hajo = await _context.Hajok
                .Where(h => h.Tipus == "Kalóz")
                .ToListAsync();
            if (hajo == null)
                return NotFound();
            return Ok(hajo);
        }

        [HttpPost]
        public async Task<IActionResult> AddHajo(Hajo hajo)
        {
            _context.Hajok.Add(hajo);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("Bérletidíj utasonként")]
        public async Task<IActionResult> GetBerletiDijPerUtas()
        {
            var result = await _context.Hajok
                .OrderBy(h => h.Nev)
                .Select(h => new
                {
                    h.Nev,
                    h.Tipus,
                    h.Utas,
                    h.Dij,
                    BerletiDijPerFő = h.Utas > 0 ? (decimal)h.Dij / h.Utas : 0
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("Három napnál hosszabb bérlések")]
        public async Task<IActionResult> GetHaromNappnalHosszabb()
        {
            var result = await _context.Turak
                .Include(t => t.Hajo)
                .Where(t => t.Nap > 3)
                .Select(t => new
                {
                    HajoNev = t.Hajo.Nev,
                    HajoTipus = t.Hajo.Tipus,
                    t.Nap,
                    HajoUtas = t.Hajo.Utas,
                })
                .ToListAsync();
            return Ok(result);
        }

        [HttpGet("Hajónkénti bevételek")]
        public async Task<IActionResult> GetHajonkentiBevetelek()
        {
            var result = await _context.Hajok
                .Select(h => new
                {
                    h.Nev,
                    Bevétel = _context.Turak
                        .Where(t => t.HajoRegiszter == h.Regiszter)
                        .Sum(t => t.Nap * h.Dij)
                })
                .ToListAsync();
            return Ok(result);
        }
    }
}
