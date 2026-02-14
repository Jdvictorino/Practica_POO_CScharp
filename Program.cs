using System;
using System.Collections.Generic;

// =========================
// Ejercicio 1: Clases y Objetos
// =========================
public class Libro
{
    // =========================
    // Propiedades
    // =========================
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int Paginas { get; set; }

    // =========================
    // Método para mostrar información del libro
    // =========================
    public void MostrarInformacion()
    {
        Console.WriteLine("=== Información del Libro ===");
        Console.WriteLine($"Título: {Titulo}");
        Console.WriteLine($"Autor: {Autor}");
        Console.WriteLine($"Páginas: {Paginas}");
        Console.WriteLine();
    }
}

// =========================
// Ejercicio 2: Herencia
// =========================
public class Persona
{
    // =========================
    // Propiedades
    // =========================
    public string Nombre { get; set; }
    public int Edad { get; set; }
}

public class Estudiante : Persona
{
    // =========================
    // Propiedad específica de Estudiante
    // =========================
    public string Grado { get; set; }

    // =========================
    // Método para mostrar información del estudiante
    // =========================
    public void MostrarInformacionEstudiante()
    {
        Console.WriteLine("=== Información del Estudiante ===");
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Edad: {Edad}");
        Console.WriteLine($"Grado: {Grado}");
        Console.WriteLine();
    }
}

// =========================
// Ejercicio 3: Polimorfismo y Encapsulamiento
// =========================
public class InstrumentoMusical
{
    // =========================
    // Encapsulamiento de propiedad Nombre
    // =========================
    private string nombre;

    public string Nombre
    {
        get { return nombre; }
        set { nombre = value; }
    }

    // =========================
    // Método virtual Tocar
    // =========================
    public virtual void Tocar()
    {
        Console.WriteLine("El instrumento está siendo tocado...");
    }
}

public class Guitarra : InstrumentoMusical
{
    // =========================
    // Método sobrescrito Tocar
    // =========================
    public override void Tocar()
    {
        Console.WriteLine("🎸 Tocando la guitarra con acordes.");
    }
}

public class Piano : InstrumentoMusical
{
    // =========================
    // Método sobrescrito Tocar
    // =========================
    public override void Tocar()
    {
        Console.WriteLine("🎹 Tocando el piano con melodía suave.");
    }
}

// =========================
// Programa Principal
// =========================
public class Program
{
    public static void Main()
    {
        // =========================
        // Ejercicio 1: Creación y uso de un objeto Libro
        // =========================
        Libro libro = new Libro
        {
            Titulo = "Cien Años de Soledad",
            Autor = "Gabriel García Márquez",
            Paginas = 471
        };
        libro.MostrarInformacion();

        // =========================
        // Ejercicio 2: Creación y uso de un objeto Estudiante
        // =========================
        Estudiante estudiante = new Estudiante
        {
            Nombre = "Juan Pérez",
            Edad = 20,
            Grado = "Ingeniería en Sistemas"
        };
        estudiante.MostrarInformacionEstudiante();

        // =========================
        // Ejercicio 3: Lista de instrumentos y polimorfismo
        // =========================
        List<InstrumentoMusical> instrumentos = new List<InstrumentoMusical>
        {
            new Guitarra { Nombre = "Guitarra eléctrica" },
            new Piano { Nombre = "Piano clásico" }
        };

        Console.WriteLine("=== Instrumentos Musicales ===");
        foreach (var instrumento in instrumentos)
        {
            Console.Write($"{instrumento.Nombre}: ");
            instrumento.Tocar();
        }

        Console.WriteLine("\n--- Fin del programa ---");
    }
}
