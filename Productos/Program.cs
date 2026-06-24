using espacioProducto;
using espacioProductoFiltrado;
using System.Reflection;
using System.Text.Json;

List<Producto> productos = new List<Producto>();
List<ProductoFiltrado> productosfiltrados = new List<ProductoFiltrado>();
string nombreArchivo = "productos1.json";
string nuevoArchivo = "Reporte.json";

controlExistenciaArchivo(nombreArchivo);
productos = LeerJson(nombreArchivo);
Filtrar(productos, productosfiltrados);

string JsonAGuardar = JsonSerializer.Serialize(productosfiltrados);
guardarArchivo(JsonAGuardar, nuevoArchivo);


void controlExistenciaArchivo(string archivo)
{
    if (!File.Exists(archivo))//si el archivo no existe da un aviso
    {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("\nEl Archivo no existe.\n");
        Console.ResetColor();//vuelve al color original
        Console.WriteLine("Agregue el archivo a la carpeta del programa\n");
    }
    else
        Console.WriteLine("\nEl Archivo Existe.\n");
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
        Console.WriteLine("\nSe creo exitosamente el archivo\n");
    }
        
}
