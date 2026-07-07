using System;

namespace AlgoritmosOrdenamientos.SelectionSort
{
    public class Prob2_OrdenarInventario
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== Ejercicio 2: Ordenar Inventario por Precio (Selection Sort) ===\n");

            // Arreglo de precios que sera ordenado de menor a mayor
            int[] precios = { 250, 120, 75, 300, 100, 180, 90, 220 };

            Console.WriteLine("Precios originales:");
            MostrarArreglo(precios);

            int comparaciones = 0;
            int intercambios = 0;
            int n = precios.Length;

            // En cada iteracion busca el menor elemento de la parte no ordenada
            for (int i = 0; i < n - 1; i++)
            {
                int indiceMinimo = i;

                // Busca el indice del menor valor restante
                for (int j = i + 1; j < n; j++)
                {
                    comparaciones++;
                    if (precios[j] < precios[indiceMinimo])
                    {
                        indiceMinimo = j;
                    }
                }

                Console.WriteLine($"\nBucle {i + 1}: Posicion del minimo encontrado = {indiceMinimo} (valor {precios[indiceMinimo]})");

                // Intercambia el minimo encontrado con la posicion actual
                if (indiceMinimo != i)
                {
                    int temp = precios[i];
                    precios[i] = precios[indiceMinimo];
                    precios[indiceMinimo] = temp;
                    intercambios++;
                }

                MostrarArreglo(precios);
            }

            Console.WriteLine("\n--- Resultado final ---");
            MostrarArreglo(precios);
            Console.WriteLine($"\nTotal de comparaciones: {comparaciones}");
            Console.WriteLine($"Total de intercambios: {intercambios}");
        }

        private static void MostrarArreglo(int[] arreglo)
        {
            Console.WriteLine("  [" + string.Join(", ", arreglo) + "]");
        }
    }
}
