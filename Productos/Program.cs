using espacioProducto;
using espacioProductoFiltrado;
using System.Text.Json;

List<Producto> productos = new List<Producto>();
List<ProductoFiltrado> productosfiltrados = new List<ProductoFiltrado>();
string nombreArchivo = "productos1.json";
string nuevoArchivo = "Reporte.json";
if (controlExistenciaArchivo(nombreArchivo))
{
    productos = LeerJson(nombreArchivo);
    Filtrar(productos, productosfiltrados);

    string JsonAGuardar = JsonSerializer.Serialize(productosfiltrados);
    guardarArchivo(JsonAGuardar, nuevoArchivo);
}
Console.WriteLine("\nFin del programa\n");




bool controlExistenciaArchivo(string archivo)
{
    if (!File.Exists(archivo))//si el archivo no existe da un aviso y devuelve false
    {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("\nEl Archivo no existe.\n");
        Console.ResetColor();//vuelve al color original
        Console.WriteLine("Agregue el archivo 'productos1.json' a la carpeta del programa\n");
        return false;
    }
    else
    {//si existe avisa y devuelve true
      Console.WriteLine("\nEl Archivo Existe.\n");
      return true;  
    }
        
}

List<Producto> LeerJson(string nombreArchivo)
{   //lee todas las lineas del archivo
    string productos = File.ReadAllText(nombreArchivo);
    //descerealiza y guarda en una lista
    List<Producto> produc = JsonSerializer.Deserialize<List<Producto>>(productos);

    return produc;
}

void Filtrar(List<Producto> productos, List<ProductoFiltrado> productosFiltrados)
{
    foreach (var producto in productos)
    {   // Crea un objeto nuevo y vacío en cada vuelta
        ProductoFiltrado objetoProductoFiltrado = new ProductoFiltrado();
        //guarda los valores de la lista que esta recorriendo
        objetoProductoFiltrado.Nombre = producto.Nombre;
        objetoProductoFiltrado.ValorTotalStock = producto.ValorTotalStock();
        // Si el producto necesita reposición, asigna 1; si no, asigna 0
        if(producto.NecesitaRepo())
        {
            objetoProductoFiltrado.NecesitaRepo = 1;
        }
        else
        {
            objetoProductoFiltrado.NecesitaRepo = 0;
        }
        // Agrega el nuevo objeto con sus datos a la nueva lista
        productosFiltrados.Add(objetoProductoFiltrado);
    }
}

void guardarArchivo(string archivo, string nombreArch)
{   //guarda en hubicacion el Path del programa
    string hubicacion = Directory.GetCurrentDirectory();
    //guarda una direccion concatenada con el nombre del archivo
    string rutaArchivo = Path.Combine(hubicacion, nombreArch);
    //controla la existencia del archivo, si no existe lo creara
    if (File.Exists(rutaArchivo))
    {
        Console.WriteLine("\nEl archivo ya existe...\n");
    }else
    {   //crea y escribe dentro del archivo
        File.WriteAllText(rutaArchivo, archivo);
        Console.WriteLine("\nSe creo exitosamente el nuevo archivo\n");
    }
        
}
