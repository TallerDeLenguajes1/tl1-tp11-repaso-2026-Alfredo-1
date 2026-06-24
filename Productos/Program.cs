controlExistenciaArchivo("productos1.json");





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