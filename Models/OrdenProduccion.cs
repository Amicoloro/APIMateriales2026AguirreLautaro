using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace APIMateriales2026AguirreLautaro.Models;

public class OrdenProduccion
{
[Key]
    public int OrdenProduccionID { get; set; }
     public int ProductoID { get; set; }
    public int Cantidad { get; set;}
    public DateTime FechaProduccion { get; set;}
    public decimal CostoEstimado { get; set;}
    public virtual Producto? Producto { get; set; }
    public virtual ICollection<OrdenProduccionDetalle>? Detalles { get; set; }
    
}

