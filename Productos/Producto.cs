using System.Diagnostics.Contracts;

namespace espacioProducto;
public class Producto
{
    public int Id {get; set;}
    public string Nombre {get; set;}
    public double Precio {get; set;}
    public int Stock {get; set;}
    public string Categoria {get; set;}
    // "Id": 1,
    // "Nombre": "Teclado Mecánico",
    // "Precio": 85.50,
    // "Stock": 12,
    // "Categoria": "Periféricos"
    public double ValorTotalStock ()
    {
        return Precio * Stock;
    }
    public bool NecesitaRepo()
    {
        if(Stock < 3){return true;}else{return false;}
    }
}