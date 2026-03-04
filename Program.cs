// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
Dictionary<string, double> estudiantes = new Dictionary<string, double>();
estudiantes.Add("Carlos",74 );
estudiantes.Add("María",88 );
estudiantes.Add("Juan", 90);

foreach (var es in estudiantes)
{
    Console.WriteLine($"El nombre del estudiante es:  { es.Key} y la nota es : {es.Value}" );
}