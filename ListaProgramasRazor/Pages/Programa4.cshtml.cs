using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ListaProgramasRazor.Pages
{
    public class Programa4Model : PageModel
    {
        public List<int> ArregloAleatorio { get; set; } = new List<int>();
        public List<int> ArregloOrdenado { get; set; } = new List<int>();

        public int Suma { get; set; }
        public double Promedio { get; set; }
        public string Moda { get; set; }
        public double Mediana { get; set; }

        public void OnGet()
        {
            Random random = new Random();

            // 1. Generar 20 números aleatorios entre 0 y 100
            for (int i = 0; i < 20; i++)
            {
                ArregloAleatorio.Add(random.Next(0, 101));
            }

            // 2. Calcular la Suma
            Suma = ArregloAleatorio.Sum();

            // 3. Calcular el Promedio (Media)
            Promedio = Math.Round(ArregloAleatorio.Average(), 2);

            // 4. Crear y ordenar el arreglo para la Mediana y visualización
            ArregloOrdenado = new List<int>(ArregloAleatorio);
            ArregloOrdenado.Sort();

            // 5. Calcular la Mediana
            // Al ser 20 elementos (número par), se promedian los dos elementos centrales (posiciones 9 y 10)
            int central1 = ArregloOrdenado[9];
            int central2 = ArregloOrdenado[10];
            Mediana = (central1 + central2) / 2.0;

            // 6. Calcular la Moda (Soporta múltiples modas)
            var grupos = ArregloAleatorio.GroupBy(n => n)
                                         .Select(g => new { Numero = g.Key, Count = g.Count() })
                                         .ToList();

            int maxRepeticiones = grupos.Max(g => g.Count);

            if (maxRepeticiones == 1)
            {
                Moda = "No hay moda (ningún número se repite)";
            }
            else
            {
                // Filtrar todos los números que tengan el conteo máximo de repeticiones
                var numerosModa = grupos.Where(g => g.Count == maxRepeticiones)
                                        .Select(g => g.Numero)
                                        .OrderBy(n => n);

                Moda = string.Join(" y ", numerosModa) + $" (se repiten {maxRepeticiones} veces)";
            }
        }
    }
}