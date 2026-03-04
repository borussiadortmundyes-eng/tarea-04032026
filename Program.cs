// See https://aka.ms/new-console-template for more information
string respuesta = "";
Dictionary< int,string> productos = new Dictionary<int, string>();
productos.Add(1,"coca cola");
productos.Add( 2,"limon");
productos.Add( 3,"banana");
do
{
    Console.Clear(); 
    Console.WriteLine("Ingrese el Id del producto:");
    int id =int.Parse(Console.ReadLine());
    if (productos.ContainsKey(id)==true)
    {
        
            Console.WriteLine($"nombre de estudiante: {id} - nota: {productos[id]}");
        productos.Remove(id);
    }
    else
    {
        Console.WriteLine("El producto no existe.");

    }
   foreach (var producto in productos)
    {
        Console.WriteLine($"Id: {producto.Key} - Nombre: {producto.Value}");
    } 
    Console.WriteLine("desea eliminar otro producto ? si/no");
    respuesta = Console.ReadLine();
}while (respuesta.ToLower() == "si"); Console.WriteLine("Gracias por usar el programa");