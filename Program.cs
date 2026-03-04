// See https://aka.ms/new-console-template for more information
string respuesta = "";
do
{
    Console.Clear();
    Dictionary<int, string> estudiantes = new Dictionary<int, string>();
    estudiantes.Add(1, "Carlos");
    estudiantes.Add(2, "María");
    estudiantes.Add(3, "Juan");
    Console.WriteLine("Lista de estudiantes:");
    foreach (var estudiante in estudiantes)
    {
        Console.WriteLine("ID: " + estudiante.Key + " Nombre: " + estudiante.Value);
    }

    Console.WriteLine("Ingrese el ID del estudiante que desea eliminar:");
    int eliiminar=int.Parse(Console.ReadLine());
    estudiantes.Remove(eliiminar);

    Console.WriteLine("Después de eliminar el estudiante :");

    foreach (var estudiante in estudiantes)
    {
        Console.WriteLine("ID: " + estudiante.Key + " Nombre: " + estudiante.Value);
    }
    Console.WriteLine("desea buscar otro usurio ? si/no");
    respuesta = Console.ReadLine();
}while (respuesta.ToLower() == "si"); Console.WriteLine("Gracias por usar el programa");