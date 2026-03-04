// See https://aka.ms/new-console-template for more information
string respuesta = "";
do
{
    Console.Clear();
    Dictionary<string, int> Usuario = new Dictionary<string, int>();
    Usuario.Add("Carlos", 1523);
    Usuario.Add( "Carla",14253);
    Usuario.Add( "Vicky",1526);
    Console.WriteLine("Ingrese el nombre del usuario:");
    string id = (Console.ReadLine());
    if (Usuario.ContainsKey(id))
    {
        Console.WriteLine("El usuario es: " +id+ " la contraseña es: " + Usuario[id]);
    }
    else
    {
        Console.WriteLine("El usuario no existe.");
    }
    Console.WriteLine("desea buscar otro usurio ? si/no");
    respuesta = Console.ReadLine();
}while (respuesta.ToLower() == "si"); Console.WriteLine("Gracias por usar el programa");