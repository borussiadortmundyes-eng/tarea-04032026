// See https://aka.ms/new-console-template for more information
Dictionary<int,string> productos = new Dictionary<int, string>();
productos.Add(1, "coca cola");
productos.Add(2, "Pepsi");
productos.Add(3, "Tortrix");

foreach (var pro in productos)
{
    
    
        Console.WriteLine($"El producto con ID {pro.Key} es: {pro.Value}");
    Console.ReadKey();
    
}
