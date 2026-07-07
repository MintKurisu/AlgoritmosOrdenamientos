using System;

namespace AlgoritmosOrdenamientos.InsertionSort
{
    public class Prob3_OrdenarLlegadas
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== Ejercicio 3: Ordenar Tiempos de Llegada (Insertion Sort) ===\n");

            // Arreglo con los tiempos de llegada 
            int[] tiempos = { 58, 54, 60, 52, 57, 56, 59 };

            Console.WriteLine("Orden de llegada de los corredores:");
            MostrarArreglo(tiempos);

            int comparaciones = 0;
            int intercambios = 0;
            int n = tiempos.Length;

            // Inserta cada elemento en la posicion correcta dentro de la parte del arreglo que ya esta ordenada.
            for (int i = 1; i < n; i++)
            {
                int actual = tiempos[i];
                int j = i - 1;

                Console.WriteLine($"\nAl agregar tiempo {actual} en la lista ya ordenada:");

                // Desplaza los elementos mayores hacia la derecha hasta encontrar la posición adecuada
                while (j >= 0)
                {
                    comparaciones++;
                    if (tiempos[j] > actual)
                    {
                        tiempos[j + 1] = tiempos[j];
                        intercambios++;
                        j--;
                    }
                    else
                    {
                        break;
                    }
                }

                // Inserta el elemento en la posicion encontrada
                tiempos[j + 1] = actual;

                MostrarArreglo(tiempos);
            }

            Console.WriteLine("\n--- Resultado final ---");
            MostrarArreglo(tiempos);
            Console.WriteLine($"\nTotal de comparaciones: {comparaciones}");
            Console.WriteLine($"Total de desplazamientos: {intercambios}");
        }

        private static void MostrarArreglo(int[] arreglo)
        {
            Console.WriteLine("  [" + string.Join(", ", arreglo) + "]");
        }
    }
}
