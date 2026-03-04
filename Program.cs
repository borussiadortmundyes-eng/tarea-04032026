// See https://aka.ms/new-console-template for more information
Dictionary<int, string> productos = new Dictionary<int, string>();
productos.Add(1, "coca cola");
productos.Add(2, "tortirx");
productos.Add(3, "pepsi");
productos.Add(4, "pachones");
productos.Add(5, "borradores");



foreach (var es in productos)
{
    Console.WriteLine($"Id: {es.Key} - Nombre: {es.Value}");
}
