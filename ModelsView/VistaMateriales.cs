using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace APIMateriales2026AguirreLautaro.Models;

public class VistaMateriales
{
    public int MaterialID { get; set; }
    public string? Descripcion { get; set;}
    public decimal PrecioCostoUnitario { get; set; }

    
}