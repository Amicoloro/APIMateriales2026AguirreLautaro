using APIMateriales2026AguirreLautaro.Data;
using APIMateriales2026AguirreLautaro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIMateriales2026AguirreLautaro.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MaterialesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public MaterialesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Materiales todos los materiales NO eliminados, cada uno con su Rubro
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Material>>> GetMateriales()
    {
        return await _context.Materiales
            .Include(m => m.Rubro)
            .Where(m => !m.Eliminado)
            .ToListAsync();
    }

    // GET: api/Materiales/5 UN material por id, con su Rubro incluido
    [HttpGet("{id}")]
    public async Task<ActionResult<Material>> GetMaterial(int id)
    {
        var material = await _context.Materiales
            .Include(m => m.Rubro)
            .FirstOrDefaultAsync(m => m.MaterialID == id && !m.Eliminado);

        if (material == null)
        {
            return NotFound();
        }

        return material;
    }

    
    // POST: api/Materiales crea un material (el RubroID debe existir en la tabla Rubros)
    [HttpPost]
    public async Task<ActionResult<Material>> PostMaterial(Material material)
    {

        // Validar que la descripción no esté vacía
        if (string.IsNullOrWhiteSpace(material.Descripcion))
        {
            return BadRequest("El nombre del material no puede estar vacío.");
        }

        if (material.PrecioCosto <= 0)
        {
            return BadRequest("El precio debe ser mayor a cero.");
        }

        bool existe = await _context.Materiales.AnyAsync(m => m.Descripcion == material.Descripcion && !m.Eliminado);
        if (existe)
        {
            return BadRequest("Ya existe un material con la misma descripción.");
        }
        _context.Materiales.Add(material);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMaterial), new { id = material.MaterialID }, material);
    }

    // PUT: api/Materiales/5 modifica un material existente
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMaterial(int id, Material material)
    {
        if (id != material.MaterialID)
        {
            return BadRequest();
            
        }

         if (material.PrecioCosto <= 0)
        {
            return BadRequest("El precio debe ser mayor a cero.");
        }

        // 1. Buscamos el material original incluyendo o sin incluir cosas, pero necesitamos su precio anterior
        var materialOriginal = await _context.Materiales
            .Where(m => m.MaterialID == id)
            .SingleOrDefaultAsync();

        if (materialOriginal == null)
        {
            return NotFound();
        }

        // Validar que la descripción no esté vacía
        if (string.IsNullOrWhiteSpace(material.Descripcion))
        {
            return BadRequest("El nombre del material no puede estar vacío.");
        }
        // Normalizamos la descripción para evitar problemas de mayúsculas/minúsculas y espacios
        material.Descripcion = material.Descripcion?.Trim().ToUpper();

        bool existe = await _context.Materiales.AnyAsync(m => m.Descripcion == material.Descripcion && !m.Eliminado && m.MaterialID != id);
        if (existe)
        {
            return BadRequest("Ya existe un material con la misma descripción.");
        }

         // Actualizamos las propiedades del material original
        materialOriginal.RubroID = material.RubroID;
        materialOriginal.Descripcion = material.Descripcion;
        materialOriginal.PrecioCosto = material.PrecioCosto;


        try
        {
            // Guardamos el material y después recalculamos los productos que lo usan.
            await _context.SaveChangesAsync();

            await RecalcularProductosMateriales(material.MaterialID, material.PrecioCosto);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MaterialExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

         return Ok(new { message = "Material actualizado y precios recalculados correctamente." });
    }


    [NonAction]
    public async Task RecalcularProductosMateriales(int MaterialID, decimal PrecioCosto)
    {
        // Buscamos todos los productos afectados por ese material
        var productosMaterial = await _context.MaterialesProductos
            .Where(cp => cp.MaterialID == MaterialID)
            .ToListAsync();

        foreach (var productoMaterial in productosMaterial)
        {
            productoMaterial.PrecioCostoUnitario = PrecioCosto;

            productoMaterial.SubTotal = PrecioCosto * productoMaterial.Cantidad;

        }
        await _context.SaveChangesAsync();

        var productosIDActualizar = await _context.MaterialesProductos
            .Where(cp => cp.MaterialID == MaterialID)
            .Select(p => p.ProductoID)
            .ToListAsync();

        foreach (var productoIDActualizar in productosIDActualizar)
        {
            decimal Importe = await RecalcularCostoProducto(productoIDActualizar);
        }


    }

    [NonAction]
    public async Task<decimal> RecalcularCostoProducto(int ProductoID)
    {
        // 1. Recalcular el nuevo costo total del producto
        var totalCostoProducto = (await _context.MaterialesProductos
            .Where(mp => mp.ProductoID == ProductoID)
            .SumAsync(mp => (decimal?)mp.SubTotal)) ?? 0; // Si no quedan materiales, devuelve 0

        // 2. Actualizar el costo del producto principal
        var producto = await _context.Productos
        .Where(p => p.ProductoID == ProductoID)
        .SingleOrDefaultAsync();
        if (producto != null)
        {
            producto.CostoTotal = totalCostoProducto;
            //     // Mantener el porcentaje de ganancia existente
            producto.PrecioVenta = producto.CostoTotal + (producto.CostoTotal * producto.PorcentajeGanancia / 100);

            await _context.SaveChangesAsync();
        }

        return totalCostoProducto;

    }

    // DELETE: api/Materiales/5 borrado lógico
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMaterial(int id)
    {
        var material = await _context.Materiales.FindAsync(id);
        if (material == null)
        {
            return NotFound();
        }

        var componeProducto = await _context.MaterialesProductos
           .AnyAsync(mp => mp.MaterialID == id && !mp.Producto.Eliminado);
        if (componeProducto == false)
        {
            material.Eliminado = true;
            await _context.SaveChangesAsync();
        }
        else
        {
            return Conflict("No se puede eliminar el material porque está asociado a un producto.");
        }
        return NoContent();
    }

    private bool MaterialExists(int id)
    {
        return _context.Materiales.Any(e => e.MaterialID == id);
    }
}