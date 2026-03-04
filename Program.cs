// See https://aka.ms/new-console-template for more information
string respuesta = "";
Dictionary<int, string> empleado = new Dictionary<int, string>();
empleado.Add(1, "Carlos");
empleado.Add(2, "María");
empleado.Add(3, "Juan");
do
{
    Console.Clear(); 
    Console.WriteLine("Ingrese el id del producto:");
    int id = int.Parse(Console.ReadLine());
    if (empleado.ContainsKey(id)==true)
    {
        Console.WriteLine("Ingrese el cambio de nombre del empleado:");
        string nombre = Console.ReadLine();
        empleado[id]= nombre;
      
    }
    else
    {
        Console.WriteLine("El empledao no existe existe.");

    }
    foreach (var item in empleado)
    {
        Console.WriteLine($"id: {item.Key} - nombre: {item.Value}");
    }
    Console.WriteLine("desea agragar otro producto ? si/no");
    respuesta = Console.ReadLine();
}while (respuesta.ToLower() == "si"); Console.WriteLine("Gracias por usar el programa");