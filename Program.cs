// See https://aka.ms/new-console-template for more information
string respuesta = "";
Dictionary< string,int> notas = new Dictionary<string,int>();
notas.Add("Carlos",75);
notas   .Add( "María",100);
notas.Add( "Juan",90);
do
{
    Console.Clear(); 
    Console.WriteLine("Ingrese el nombre del estudiante:");
    string id =(Console.ReadLine());
    if (notas.ContainsKey(id)==true)
    {
        
            Console.WriteLine($"nombre de estudiante: {id} - nota: {notas[id]}");
        

    }
    else
    {
        Console.WriteLine("El empledao no existe existe.");

    }
   
    Console.WriteLine("desea agragar otro producto ? si/no");
    respuesta = Console.ReadLine();
}while (respuesta.ToLower() == "si"); Console.WriteLine("Gracias por usar el programa");