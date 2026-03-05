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
            Console.WriteLine("2. eliminar producto");
            Console.WriteLine("3. Mostrar productos");
            Console.WriteLine("4. Salir");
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
                    Console.Write("Ingrese ID del producto: ");
                    id = int.Parse(Console.ReadLine());
                    if (productos.ContainsKey(id))
                    {
                        productos.Remove(id);
                        Console.WriteLine("producto eliminado");
                        Console.ReadKey();
                        break;
                    }
                    else
                    {

                        Console.Write(" Id no encontrado ");
                       
                    }
                    Console.ReadKey();
                    break;

                case 3:
                    Console.WriteLine("Lista de productos:");

                    foreach (var est in productos)
                    {
                        Console.WriteLine("ID: " + est.Key + " Nombre: " + est.Value);
                    }
                    Console.ReadKey();
                    Console.WriteLine();
                    break;

                case 4:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opcion no valida");
                    break;
            }

        } while (opcion != 4);
    }
}