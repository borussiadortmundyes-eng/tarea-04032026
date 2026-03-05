// See https://aka.ms/new-console-template for more information
Dictionary<int, string> empleados = new Dictionary<int, string>();

empleados.Add(1, "Oscar");
empleados.Add(2, "Romeo");
empleados.Add(3, "Angela");
empleados.Add(4, "Vicky");
empleados.Add(5, "Enrique");

foreach (var emp in empleados)
{
    Console.WriteLine("ID: " + emp.Key + " Nombre: " + emp.Value);
}
