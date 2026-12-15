using API_UTN_001.Data;
using API_UTN_001.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class FacturaController : ControllerBase
{
    private readonly AppDbContext _context;

    public FacturaController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/facturas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Factura>>> GetFacturas()
    {
        return await _context.Facturas.ToListAsync();
    }

    // GET: api/facturas/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Factura>> GetFactura(int id)
    {
        var factura = await _context.Facturas.Where(f=> f.Id == id).
            Include(f => f.Cliente).
            Include(f=> f.Proveedor).
            Include(f=> f.FacturaDetalle).
            ToListAsync();

        if (factura == null || factura.Count == 0)
        {
            return NotFound();
        }

        return factura[0];
    }

    // POST: api/facturas
    [HttpPost]
    public async Task<ActionResult<Factura>> PostFactura(Factura factura)
    {
        _context.Facturas.Add(factura);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetFactura), new { id = factura.Id }, factura);
    }

    // PUT: api/facturas/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutFactura(int id, Factura factura)
    {
        if (id != factura.Id)
        {
            return BadRequest();
        }

        _context.Entry(factura).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Facturas.Any(e => e.Id == id))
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

    // DELETE: api/facturas/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFactura(int id)
    {
        var factura = await _context.Facturas.FindAsync(id);
        if (factura == null)
        {
            return NotFound();
        }

        _context.Facturas.Remove(factura);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}