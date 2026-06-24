using espacioProducto;
using espacioProductoFiltrado;
using System.Reflection;
using System.Text.Json;

List<Producto> productos = new List<Producto>();
List<ProductoFiltrado> productosfiltrados = new List<ProductoFiltrado>();

string nombreArchivo = "productos1.json";
controlExistenciaArchivo(nombreArchivo);
productos = LeerJson(nombreArchivo);
Filtrar(productos, productosfiltrados);



void controlExistenciaArchivo(string archivo)
{
    if (!File.Exists(archivo))//si el archivo existe avisara
    {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("\nEl Archivo no existe.\n");//mostrarlo en rojo
        Console.ResetColor();//vuelve al color original
    }
    else
        Console.WriteLine("\nEl Archivo Existe.\n");//mostrarlo en rojo
}

List<Producto> LeerJson(string nombreArchivo)
{
    string productos = File.ReadAllText(nombreArchivo);
    List<Producto> produc = JsonSerializer.Deserialize<List<Producto>>(productos);

    return produc;
}

void Filtrar(List<Producto> productos, List<ProductoFiltrado> productosFiltrados)
{
    foreach (var producto in productos)
    {
        ProductoFiltrado objetoProductoFiltrado = new ProductoFiltrado();
        objetoProductoFiltrado.Nombre = producto.Nombre;
        objetoProductoFiltrado.ValorTotalStock = producto.ValorTotalStock();
        if(producto.NecesitaRepo())
        {
            objetoProductoFiltrado.NecesitaRepo = 1;
        }
        else
        {
            objetoProductoFiltrado.NecesitaRepo = 0;
        }

        productosFiltrados.Add(objetoProductoFiltrado);
    }
}
