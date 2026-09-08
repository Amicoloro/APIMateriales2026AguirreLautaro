using APIMateriales2026AguirreLautaro.Data;
using APIMateriales2026AguirreLautaro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIMateriales2026AguirreLautaro.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InformesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public InformesController(ApplicationDbContext context)
    {
        _context = context;
    }
   
   //metodo para buscar Productos y los materiales que lo componen

        [HttpGet("MaterialesPorProducto")]
        public async Task<ActionResult<IEnumerable<VistaProductoMateriales>>> GetMaterialesPorProducto(int id)
        {
            //INICIAMOS UN LISTADO VACIO PARA MOSTRAR EN PANTALLA LUEGO DE HABER COMPLETADO LOS DATOS
            List<VistaProductoMateriales> productosMostrar = new List<VistaProductoMateriales>();

            //BUSCAMOS TODOS LOS productos ACTIVOS DE LA BASE DE DATOS
            var productos = await _context.Productos.Where(a => !a.Eliminado).ToListAsync();

            //POR CADA producto LO RECORREMOS PARA BUSCAR SUS MATERIALES
            foreach (var producto in productos.OrderByDescending(a => a.Descripcion))
            {
                //INSERTAR LOS DATOS DEL PRIMER NIVEL QUE SERIA EL producto
                var productoMostrar = new VistaProductoMateriales
                {
                    ProductoID = producto.ProductoID,
                    Descripcion = producto.Descripcion,
                    CostoTotal = producto.CostoTotal,
                    PorcentajeGanancia = producto.PorcentajeGanancia,
                    PrecioVenta = producto.PrecioVenta,
                    ListadoMateriales = new List<VistaMateriales>()
                };
                productosMostrar.Add(productoMostrar);

                //LUEGO DEBEMOS BUSCAR LOS MATERIALES DEL producto
                var materialesProducto = _context.MaterialesProductos
                .Where(a => a.ProductoID == producto.ProductoID).ToList();
                foreach (var materialProducto in materialesProducto)
                {
                    //POR CADA material producto BUSCAR LA INFO DE materiales
                    var material = _context.Materiales
                    .Where(a => a.MaterialID == materialProducto.MaterialID).Single();

                    var materialMostrar = new VistaMateriales
                    {
                        MaterialID = materialProducto.MaterialProductoID,
                        Descripcion = material.Descripcion,
                        PrecioCostoUnitario = materialProducto.PrecioCostoUnitario,
                    };
                    productoMostrar.ListadoMateriales.Add(materialMostrar);
                }
            }

            return productosMostrar.ToList();
        }
    }
    