using System;


public class Estante
{
    public int NumeroEstante { get; set; }
    public int CapacidadMaxima { get; set; }
    public List<Libro> LibrosEnEstante { get; set; } = new List<Libro>();


    public void MostrarContenido()
    {   
        Console.WriteLine("--------------------------------------");
        Console.WriteLine($"Número de Estante: {NumeroEstante}");
        Console.WriteLine($"Capacidad Máxima: {CapacidadMaxima} libros");
        Console.WriteLine("Libros en el Estante: ");

        foreach (Libro libro in LibrosEnEstante)
        {
            libro.MostrarInformacion();
            Console.WriteLine("");
        }
    }
}