using System;

public class Libro
{
    // Propiedades de la clase Libro
    public string Nombre { get; set; }
    public string Autor { get; set; }
    
    private int añoEdicion;
    public int AñoEdicion
    {
        get => añoEdicion;
        set
        {
            if (value <= DateTime.Now.Year)
            {
                añoEdicion = value;
            }
            else
            {
                throw new ArgumentException("El año de edición no puede ser mayor al año actual.");
            }
        }
    }

    // Constructor de la clase Libro
    public Libro(string nombre, string autor, int añoEdicion)
    {
        Nombre = nombre;
        Autor = autor;
        AñoEdicion = añoEdicion;
    }

    // Método para verificar si el libro es reciente
    public bool EsReciente()
    {
        return (DateTime.Now.Year - AñoEdicion) < 1;
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Libro: '{Nombre}' por {Autor} ({AñoEdicion})");
    }
}

// Clase Biblioteca para manejar una colección de libros
public class Biblioteca
{
    private Libro[] libros;
    private int cantidad;

    public Biblioteca(int capacidad)
    {
        libros = new Libro[capacidad];
        cantidad = 0;
    }

    public void AgregarLibro(Libro libro)
    {
        if (cantidad < libros.Length)
        {
            libros[cantidad] = libro;
            cantidad++;
        }
        else
        {
            Console.WriteLine("La biblioteca está llena.");
        }
    }

    public void EvaluarLibrosRecientes()
    {
        Console.WriteLine("\nLibros con menos de un año de antigüedad:");
        foreach (var libro in libros)
        {
            if (libro != null && libro.EsReciente())
            {
                libro.MostrarInformacion();
            }
        }
    }
}

// Código principal para evaluar la biblioteca
class Program
{
    static void Main()
    {
        // Crear biblioteca con capacidad para 5 libros
        Biblioteca biblioteca = new Biblioteca(5);
        
        // Añadir libros (suponiendo que el año actual es 2025)
        biblioteca.AgregarLibro(new Libro("C# Avanzado", "María", 2025));  // Reciente
        biblioteca.AgregarLibro(new Libro("Aprendiendo .NET", "Juan ", 2024));  // Reciente si es 2025
        biblioteca.AgregarLibro(new Libro("Fundamentos de Programación", "Ana", 2020));  // No reciente
        
        // Evaluar libros recientes
        biblioteca.EvaluarLibrosRecientes();
    }
}