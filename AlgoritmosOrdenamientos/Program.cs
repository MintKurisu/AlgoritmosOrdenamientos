using AlgoritmosOrdenamientos.BubbleSort;
using AlgoritmosOrdenamientos.InsertionSort;
using AlgoritmosOrdenamientos.SelectionSort;
using System;

namespace AlgoritmosOrdenamientos
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Prob1_OrdenarLibros.Ejecutar();
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();

            Prob2_OrdenarInventario.Ejecutar();
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();

            Prob3_OrdenarLlegadas.Ejecutar();
            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
