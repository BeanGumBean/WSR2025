using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APIDBTRAIN4.Manager;
using DBLib;

namespace APIDBTRAIN4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusOfEventsController : ControllerBase
    {
        private readonly ContextDB _context;

        public StatusOfEventsController(ContextDB context)
        {
            _context = context;
        }

        // GET: api/StatusOfEvents
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StatusOfEvent>>> GetStatusOfEvent()
        {
            return await _context.StatusOfEvent.ToListAsync();
        }

        // GET: api/StatusOfEvents/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StatusOfEvent>> GetStatusOfEvent(int id)
        {
            var statusOfEvent = await _context.StatusOfEvent.FindAsync(id);

            if (statusOfEvent == null)
            {
                return NotFound();
            }

            return statusOfEvent;
        }

        // PUT: api/StatusOfEvents/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStatusOfEvent(int id, StatusOfEvent statusOfEvent)
        {
            if (id != statusOfEvent.Id)
            {
                return BadRequest();
            }

            _context.Entry(statusOfEvent).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StatusOfEventExists(id))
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

        // POST: api/StatusOfEvents
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<StatusOfEvent>> PostStatusOfEvent(StatusOfEvent statusOfEvent)
        {
            _context.StatusOfEvent.Add(statusOfEvent);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetStatusOfEvent", new { id = statusOfEvent.Id }, statusOfEvent);
        }

        // DELETE: api/StatusOfEvents/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStatusOfEvent(int id)
        {
            var statusOfEvent = await _context.StatusOfEvent.FindAsync(id);
            if (statusOfEvent == null)
            {
                return NotFound();
            }

            _context.StatusOfEvent.Remove(statusOfEvent);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool StatusOfEventExists(int id)
        {
            return _context.StatusOfEvent.Any(e => e.Id == id);
        }
    }
}
