using APIMateriales2026AguirreLautaro.Data;
using APIMateriales2026AguirreLautaro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIMateriales2026AguirreLautaro.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdenProduccionController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public OrdenProduccionController(ApplicationDbContext context)
    {
        _context = context;
    }

//Get: api/OrdeneProduccion
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrdenProduccion>>> GetOrdenesProduccion()
    {
        return await _context.OrdenesProduccion
        .Include(op => op.Producto)
        .ToListAsync();
    }

   //GET: api/OrdenesProduccion/5
    [HttpGet("{id}")]
    public async Task<ActionResult<OrdenProduccion>> GetOrdenProduccion(int id)
    {
        var ordenProduccion = await _context.OrdenesProduccion
        .Include(op => op.Producto)
        .FirstOrDefaultAsync(op => op.OrdenProduccionID == id);

        if (ordenProduccion == null)
        {
            return NotFound();
        }
        return ordenProduccion;
    }

     //POST: api/OrdenesProduccion
    [HttpPost]
    public async Task<ActionResult<OrdenProduccion>> PostOrdenProduccion(OrdenProduccion ordenProduccion)
    {

         if (ordenProduccion.Cantidad <= 0)
        {
            return BadRequest("La cantidad no puede ser menor o igual a cero.");
        }

        var producto = await _context.Productos.FirstOrDefaultAsync(p => p.ProductoID == ordenProduccion.ProductoID && !p.Eliminado);
        if (producto == null)
        {
            return BadRequest("El producto no existe o fue eliminado.");
        }

        ordenProduccion.CostoEstimado = ordenProduccion.Cantidad * producto.CostoTotal;

        _context.OrdenesProduccion.Add(ordenProduccion);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOrdenProduccion), new { id = ordenProduccion.OrdenProduccionID }, ordenProduccion);
       
       
        
    }
   
}