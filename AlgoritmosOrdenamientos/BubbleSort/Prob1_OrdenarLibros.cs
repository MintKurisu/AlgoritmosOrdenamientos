using AlgoritmosOrdenamientos.Entidades;
using System;

namespace AlgoritmosOrdenamientos.BubbleSort
{
    public class Prob1_OrdenarLibros
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== Ejercicio 1: Ordenar Libros por Titulo (Bubble Sort) ===\n");

            // Arreglo de libros 
            Libro[] libros = new Libro[]
            {
                new Libro(1, "El Principito", "Antoine de Saint-Exupery"),
                new Libro(2, "Cien Años de Soledad", "Gabriel Garcia Marquez"),
                new Libro(3, "Don Quijote de la Mancha", "Miguel de Cervantes"),
                new Libro(4, "La Odisea", "Homero"),
                new Libro(5, "Rayuela", "Julio Cortazar"),
                new Libro(6, "Ficciones", "Jorge Luis Borges"),
            };

            Console.WriteLine("Lista original:");
            MostrarLibros(libros);

            int comparaciones = 0;
            int intercambios = 0;
            int n = libros.Length;

            // Bubble Sort optimizado para corte temprano
            for (int i = 0; i < n - 1; i++)
            {
                bool huboIntercambio = false;

                for (int j = 0; j < n - 1 - i; j++)
                {
                    comparaciones++;
                    if (string.Compare(libros[j].Titulo, libros[j + 1].Titulo) > 0)
                    {
                        // Intercambio de posiciones al estar los titulos fuera de orden
                        Libro temp = libros[j];
                        libros[j] = libros[j + 1];
                        libros[j + 1] = temp;
                        intercambios++;
                        huboIntercambio = true;
                    }
                }

                Console.WriteLine($"\nBucle {i + 1}:");
                MostrarLibros(libros);

                // Si no hubo intercambios, el arreglo ya esta ordenado
                if (!huboIntercambio)
                {
                    Console.WriteLine("No hubo intercambios, el arreglo ya esta ordenado.");
                    break;
                }
            }

            Console.WriteLine("\n--- Resultado final ---");
            MostrarLibros(libros);
            Console.WriteLine($"\nTotal de comparaciones: {comparaciones}");
            Console.WriteLine($"Total de intercambios: {intercambios}");
        }

        private static void MostrarLibros(Libro[] libros)
        {
            foreach (Libro libro in libros)
            {
                Console.WriteLine($"  [{libro.Id}] {libro.Titulo} - {libro.Autor}");
            }
        }
    }
}
