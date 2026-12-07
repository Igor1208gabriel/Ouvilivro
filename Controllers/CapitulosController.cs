using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ouvilivro.Models;

[Route("api/[controller]")]
[ApiController]
public class CapitulosController : ControllerBase
{
    private readonly OuvilivroContext _context;
    public CapitulosController(OuvilivroContext context)
    {
        _context = context;
    }

    // GET: api/Capitulo
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Capitulo>>> GetCapitulo()
    {
        return await _context.Capitulo.ToListAsync();
    }

    // GET: api/Capitulo/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Capitulo>> GetCapitulo(int id)
    {
        var capitulo = await _context.Capitulo.FindAsync(id);

        if (capitulo == null)
        {
            return NotFound();
        }

        return capitulo;
    }

    // PUT: api/Capitulo/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCapitulo(int? id, Capitulo capitulo)
    {
        if (id != capitulo.Id)
        {
            return BadRequest();
        }

        _context.Entry(capitulo).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CapituloExists(id))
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

    // POST: api/Capitulo
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Capitulo>> PostCapitulo(Capitulo capitulo)
    {
        _context.Capitulo.Add(capitulo);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetCapitulo", new { id = capitulo.Id }, capitulo);
    }

    // DELETE: api/Capitulo/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCapitulo(int? id)
    {
        var capitulo = await _context.Capitulo.FindAsync(id);
        if (capitulo == null)
        {
            return NotFound();
        }

        _context.Capitulo.Remove(capitulo);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CapituloExists(int? id)
    {
        return _context.Capitulo.Any(e => e.Id == id);
    }
}
