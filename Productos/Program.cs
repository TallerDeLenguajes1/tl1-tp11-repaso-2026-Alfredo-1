using espacioProducto;
using espacioProductoFiltrado;
using System.Text.Json;

List<Producto> productos = new List<Producto>();
List<ProductoFiltrado> productosfiltrados = new List<ProductoFiltrado>();

string nombreArchivo = "productos1.json";
controlExistenciaArchivo(nombreArchivo);
productos = LeerJson(nombreArchivo);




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
