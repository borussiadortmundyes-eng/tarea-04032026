// See https://aka.ms/new-console-template for more information
Dictionary<int, string>ciudades = new Dictionary<int, string>();
ciudades.Add(1, "Guatemala");
ciudades.Add(2, "Madrid");
ciudades.Add(3, "Paris");
ciudades.Add(4, "Berlin");
ciudades.Add(5, "Roma");
Console.WriteLine("codigos de las ciudades:");
foreach (var c in ciudades.Keys)
{
    Console.Write(c + " ");
}
Console.WriteLine("ciudades:");
foreach (var c in ciudades.Values)
{
    Console.Write(c + " ");
}
