using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Assignments_11._3.Data;
using Assignments_11._3.Model;

namespace Assignments_11._3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LiverpoolPlayersController : ControllerBase
    {
        private readonly PlayerContext _context;

        public LiverpoolPlayersController(PlayerContext context)
        {
            _context = context;
        }

        // GET: api/LiverpoolPlayers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LiverpoolPlayer>>> GetLiverpoolPlayers()
        {
            return await _context.LiverpoolPlayers.ToListAsync();
        }

        // GET: api/LiverpoolPlayers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<LiverpoolPlayer>> GetLiverpoolPlayer(int id)
        {
            var liverpoolPlayer = await _context.LiverpoolPlayers.FindAsync(id);

            if (liverpoolPlayer == null)
            {
                return NotFound();
            }

            return liverpoolPlayer;
        }

        // PUT: api/LiverpoolPlayers/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLiverpoolPlayer(int id, LiverpoolPlayer liverpoolPlayer)
        {
            if (id != liverpoolPlayer.Id)
            {
                return BadRequest();
            }

            _context.Entry(liverpoolPlayer).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LiverpoolPlayerExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/LiverpoolPlayers
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<LiverpoolPlayer>> PostLiverpoolPlayer(LiverpoolPlayer liverpoolPlayer)
        {
            _context.LiverpoolPlayers.Add(liverpoolPlayer);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetLiverpoolPlayer", new { id = liverpoolPlayer.Id }, liverpoolPlayer);
        }

        // DELETE: api/LiverpoolPlayers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLiverpoolPlayer(int id)
        {
            var liverpoolPlayer = await _context.LiverpoolPlayers.FindAsync(id);
            if (liverpoolPlayer == null)
            {
                return NotFound();
            }

            _context.LiverpoolPlayers.Remove(liverpoolPlayer);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LiverpoolPlayerExists(int id)
        {
            return _context.LiverpoolPlayers.Any(e => e.Id == id);
        }
    }
}
