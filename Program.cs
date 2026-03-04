// See https://aka.ms/new-console-template for more information
Dictionary<string, int> notas = new Dictionary<string, int>();

notas.Add("Oscar", 90);
notas.Add("Maria", 85);
notas.Add("Juan", 95);

double suma = 0;

foreach (var estudiante in notas)
{
    Console.WriteLine($"Estudiante: {estudiante.Key} - Nota: {estudiante.Value}");
    suma += estudiante.Value;
}

double promedio = suma / notas.Count;

Console.WriteLine($"Promedio general: {promedio}");
