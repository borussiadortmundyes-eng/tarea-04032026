// See https://aka.ms/new-console-template for more information
string respuesta = "";
do
{
    Console.Clear();
    Dictionary<int, string> ciudad = new Dictionary<int, string>();
    ciudad.Add(1, "alemania");
    ciudad.Add(2, "España");
    ciudad.Add(3, "Holanda");
    Console.WriteLine("Ingrese el ID del estudiante:");
    int id = int.Parse(Console.ReadLine());
    if (ciudad.ContainsKey(id))
    {
        Console.WriteLine("El codigo de la ciudad es: " + ciudad[id], " y el nombre de la ciudad es: " + ciudad.Values);
    }
    else
    {
        Console.WriteLine("El ID no existe.");
    }
    Console.WriteLine("desea buscar otra ciudad ? si/no");
    respuesta = Console.ReadLine();
}while (respuesta.ToLower() == "si"); Console.WriteLine("Gracias por usar el programa");