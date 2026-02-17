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
    public class TypeOfEventsController : ControllerBase
    {
        private readonly ContextDB _context;

        public TypeOfEventsController(ContextDB context)
        {
            _context = context;
        }

        // GET: api/TypeOfEvents
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TypeOfEvent>>> GetTypeOfEvent()
        {
            return await _context.TypeOfEvent.ToListAsync();
        }

        // GET: api/TypeOfEvents/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TypeOfEvent>> GetTypeOfEvent(int id)
        {
            var typeOfEvent = await _context.TypeOfEvent.FindAsync(id);

            if (typeOfEvent == null)
            {
                return NotFound();
            }

            return typeOfEvent;
        }

        // PUT: api/TypeOfEvents/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTypeOfEvent(int id, TypeOfEvent typeOfEvent)
        {
            if (id != typeOfEvent.Id)
            {
                return BadRequest();
            }

            _context.Entry(typeOfEvent).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TypeOfEventExists(id))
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

        // POST: api/TypeOfEvents
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TypeOfEvent>> PostTypeOfEvent(TypeOfEvent typeOfEvent)
        {
            _context.TypeOfEvent.Add(typeOfEvent);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTypeOfEvent", new { id = typeOfEvent.Id }, typeOfEvent);
        }

        // DELETE: api/TypeOfEvents/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTypeOfEvent(int id)
        {
            var typeOfEvent = await _context.TypeOfEvent.FindAsync(id);
            if (typeOfEvent == null)
            {
                return NotFound();
            }

            _context.TypeOfEvent.Remove(typeOfEvent);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TypeOfEventExists(int id)
        {
            return _context.TypeOfEvent.Any(e => e.Id == id);
        }
    }
}
