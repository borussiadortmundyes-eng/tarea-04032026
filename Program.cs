using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Dictionary<int, string> estudiantes = new Dictionary<int, string>();
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("1. Agregar estudiante");
            Console.WriteLine("2. Mostrar estudiantes");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opcion: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese ID del estudiante: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Ingrese nombre del estudiante: ");
                    string nombre = Console.ReadLine();

                    estudiantes.Add(id, nombre);
                    Console.WriteLine("Estudiante agregado.");
                    break;

                case 2:
                    Console.WriteLine("Lista de estudiantes:");

                    foreach (var est in estudiantes)
                    {
                        Console.WriteLine("ID: " + est.Key + " Nombre: " + est.Value);
                    }

                    Console.WriteLine();
                    break;

                case 3:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opcion no valida");
                    break;
            }

        } while (opcion != 3);
    }
}