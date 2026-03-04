// See https://aka.ms/new-console-template for more information
Dictionary<int, string>ciudades = new Dictionary<int, string>();
ciudades.Add(1, "Germany");
ciudades.Add(2, "Spain");
ciudades.Add(3, "Guatemala");




foreach (var es in ciudades)
{
    Console.WriteLine($"Id: {es.Key}");
    Console.WriteLine($"  Nombre: {es.Value}");
}
