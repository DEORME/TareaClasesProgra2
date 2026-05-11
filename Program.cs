using System;

class Program {
static void Main(string[] args)
{
    Libro libro1 = new Libro("El Sobrino Del Mago", "C.S Lewis", 1955);
    Libro libro2 = new Libro("El Leon, La Bruja y El Ropero", "C.S Lewis", 1950);
    Libro libro3 = new Libro("El Caballo Y el Muchacho", "C.S Lewis", 1954);

    Persona persona1 = new Persona("Dennis ", "Mejia", 25);
    Persona persona2 = new Persona("Marcela ", "Bardales", 27);

    Console.WriteLine("---------- Saludos de las personas ----------");
    Console.WriteLine();
    persona1.Saludar();
    persona2.Saludar();
    Console.WriteLine();
    Console.WriteLine("----------------------------------------------");

    Estante estante1 = new Estante { NumeroEstante = 1, CapacidadMaxima = 10 };

    estante1.LibrosEnEstante = new List<Libro>();
    estante1.LibrosEnEstante.Add(libro1);
    estante1.LibrosEnEstante.Add(libro2);
    estante1.LibrosEnEstante.Add(libro3);

    Console.WriteLine("----------Informacion de los libros ----------");
    Console.WriteLine();
    libro1.MostrarInformacion();
    Console.WriteLine();
    libro2.MostrarInformacion();
    Console.WriteLine();
    libro3.MostrarInformacion();
    Console.WriteLine();
    Console.WriteLine("----------------------------------------------");

    Console.WriteLine("---------- Contenido completo del Estante ----------");
    Console.WriteLine();
    estante1.MostrarContenido();
    Console.WriteLine();
    Console.WriteLine("-----------------------------------------------");
}
}