using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace APIMateriales2026AguirreLautaro.Models;

public class OrdenProduccionDetalle
{
[Key]
    public int OrdenProduccionDetalleID { get; set; }
     public int OrdenProduccionID { get; set; }
     public int MaterialID { get; set; }
    public int CantidadNecesaria { get; set;}
    public decimal PrecioCostoUnitario { get; set;}
    public decimal SubTotal { get; set;}
    public virtual OrdenProduccion? OrdenProduccion { get; set; }
    public virtual Material? Material { get; set; }

}