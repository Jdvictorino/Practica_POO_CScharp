using System;
using System.Collections.Generic;

namespace PracticaEstudiantes
{
    // ==========================================
    // EJERCICIO 1: Clases y Objetos
    // ==========================================

    public class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Paginas { get; set; }

        public void MostrarInformacion()
        {
            Console.WriteLine($"Título: {Titulo}, Autor: {Autor}, Páginas: {Paginas}");
        }
    }

    // ==========================================
    // EJERCICIO 2: Herencia
    // ==========================================

    public class Persona
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
    }

    public class Estudiante : Persona
    {
        public string Grado { get; set; }

        public void MostrarInformacionEstudiante()
        {
            Console.WriteLine($"Nombre: {Nombre}, Edad: {Edad}, Grado: {Grado}");
        }
    }

    // ==========================================
    // EJERCICIO 3: Polimorfismo y Encapsulamiento
    // ==========================================

    public class InstrumentoMusical
    {
        // Ejemplo de encapsulamiento
        protected string nombre;

        public virtual void Tocar()
        {
            Console.WriteLine("El instrumento está siendo tocado.");
        }
    }

    public class Guitarra : InstrumentoMusical
    {
        public override void Tocar()
        {
            Console.WriteLine("La guitarra está sonando.");
        }
    }

    public class Piano : InstrumentoMusical
    {
        public override void Tocar()
        {
            Console.WriteLine("El piano está sonando.");
        }
    }

    // ==========================================
    // PROGRAMA PRINCIPAL (Main)
    // ==========================================
    class Program
    {
        static void Main(string[] args)
        {
            // PRUEBA EJERCICIO 1
            Console.WriteLine("--- EJERCICIO 1: Clases y Objetos ---");
            Libro libro1 = new Libro();
            libro1.Titulo = "Cien Años de Soledad";
            libro1.Autor = "Gabriel García Márquez";
            libro1.Paginas = 417;
            libro1.MostrarInformacion();

            // PRUEBA EJERCICIO 2
            Console.WriteLine("\n--- EJERCICIO 2: Herencia ---");
            Estudiante estudiante1 = new Estudiante();
            estudiante1.Nombre = "Carlos";
            estudiante1.Edad = 20;
            estudiante1.Grado = "Ingeniería";
            estudiante1.MostrarInformacionEstudiante();

            // PRUEBA EJERCICIO 3
            Console.WriteLine("\n--- EJERCICIO 3: Polimorfismo ---");
            List<InstrumentoMusical> instrumentos = new List<InstrumentoMusical>
            {
                new Guitarra(),
                new Piano()
            };

            foreach (var instrumento in instrumentos)
            {
                instrumento.Tocar();
            }

            // Mantener la consola abierta para ver resultados
            Console.ReadLine();
        }
    }
}