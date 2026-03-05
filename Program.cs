using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Dictionary<int, string> productos = new Dictionary<int, string>();
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("1. Agregar producto");
            Console.WriteLine("2. Salir");
            Console.Write("Seleccione una opcion: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese ID del producto: ");
                    int id = int.Parse(Console.ReadLine());
                    if (productos.ContainsKey(id))
                    {
                        Console.WriteLine("ID ya existe. Intente con otro ID.");
                        Console.ReadKey();
                        break;
                    }
                    else
                    {

                        Console.Write("Ingrese nombre del producto: ");
                        string nombre = Console.ReadLine();

                        productos.Add(id, nombre);
                        Console.WriteLine("producto agregado.");
                    }
                    Console.ReadKey();
                    break;
      

                case 2:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opcion no valida");
                    break;
            }

        } while (opcion != 2);
    }
}