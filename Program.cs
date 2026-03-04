// See https://aka.ms/new-console-template for more information
Dictionary<int, string> estudiantes = new Dictionary<int, string>();
estudiantes.Add(1, "Carlos");
estudiantes.Add(2, "María");
estudiantes.Add(3, "Juan");
Console.WriteLine("Ingrese el ID del estudiante:");
int id = int.Parse(Console.ReadLine());
if (estudiantes.ContainsKey(id))
{
    Console.WriteLine("El nombre del estudiante es: " + estudiantes[id]);
}
else
{
    Console.WriteLine("El ID no existe.");
}
