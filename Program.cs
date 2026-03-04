// See https://aka.ms/new-console-template for more information
string respuesta = "";
Dictionary<int, string> producto = new Dictionary<int, string>();
do
{
    Console.Clear(); 
    Console.WriteLine("Ingrese el id del producto:");
    int id = int.Parse(Console.ReadLine());
    if (producto.ContainsKey(id)==true)
    {
        Console.WriteLine("El codigo del producto ya existe.");
    }
    else
    {
        Console.WriteLine("Ingrese el nombre del producto:");
        string nombre = Console.ReadLine();
        producto.Add(id,nombre);         
        
    }
    foreach (var item in producto)
    {
        Console.WriteLine($"id: {item.Key} - nombre: {item.Value}");
    }
    Console.WriteLine("desea agragar otro producto ? si/no");
    respuesta = Console.ReadLine();
}while (respuesta.ToLower() == "si"); Console.WriteLine("Gracias por usar el programa");