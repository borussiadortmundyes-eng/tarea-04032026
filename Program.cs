// See https://aka.ms/new-console-template for more information

Dictionary< int,string> estudiantes = new Dictionary<int, string>();
estudiantes.Add(1,"Oscar");
estudiantes.Add( 2,"Romeo");
estudiantes.Add( 3,"Enrique");
estudiantes.Add(4, "Angela");
estudiantes.Add(5, "Vicky");

 
    
   foreach (var es in estudiantes)
    {
        Console.WriteLine($"Id: {es.Key} - Nombre: {es.Value}");
    } 
   
