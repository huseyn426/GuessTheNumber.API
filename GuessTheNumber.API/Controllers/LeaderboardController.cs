using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GuessTheNumber.API.Data;
using GuessTheNumber.API.Models;

namespace GuessTheNumber.API.Controllers
{
    public class LeaderboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LeaderboardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetTop()
        {
            var scores = await _context.Scores
                .OrderBy(x => x.Attempts)
                .Take(10)
                .ToListAsync();

            return Ok(scores);
        }

        [HttpPost]
        public async Task<IActionResult> AddScore(Score score)
        {
            _context.Scores.Add(score);
            await _context.SaveChangesAsync();

            return Ok(score);
        }
    }
}

