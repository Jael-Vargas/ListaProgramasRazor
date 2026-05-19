using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;

namespace ListaProgramasRazor.Pages
{
    public class Programa3Model : PageModel
    {
        [BindProperty]
        public double A { get; set; }

        [BindProperty]
        public double B { get; set; }

        [BindProperty]
        public double X { get; set; }

        [BindProperty]
        public double Y { get; set; }

        [BindProperty]
        public int N { get; set; }

        public double? ResultadoFinal { get; set; }
        public List<string> HistorialPasos { get; set; } = new List<string>();

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (N < 0)
            {
                ModelState.AddModelError("N", "El exponente (n) debe ser un número entero mayor o igual a cero.");
                return;
            }

            double sumaTotal = 0;
            double terminoAX = A * X;
            double terminoBY = B * Y;

            // Ejecutar la sumatoria desde k = 0 hasta n
            for (int k = 0; k <= N; k++)
            {
                double combinacion = CalcularCombinacion(N, k);
                double potenciaAX = Math.Pow(terminoAX, N - k);
                double potenciaBY = Math.Pow(terminoBY, k);

                double valorTermino = combinacion * potenciaAX * potenciaBY;
                sumaTotal += valorTermino;

                // Guardamos el desglose de cada término para mostrarlo en la interfaz
                HistorialPasos.Add($"k = {k}: ⟮{combinacion}⟯ × ⟮{Math.Round(potenciaAX, 4)}⟯ × ⟮{Math.Round(potenciaBY, 4)}⟯ = {Math.Round(valorTermino, 4)}");
            }

            ResultadoFinal = Math.Round(sumaTotal, 4);
        }

        // Método para calcular combinaciones: n! / (k! * (n-k)!)
        private double CalcularCombinacion(int n, int k)
        {
            if (k == 0 || k == n) return 1;
            return Factorial(n) / (Factorial(k) * Factorial(n - k));
        }

        // Método para calcular el factorial de un número
        private double Factorial(int numero)
        {
            if (numero <= 1) return 1;
            double resultado = 1;
            for (int i = 2; i <= numero; i++)
            {
                resultado *= i;
            }
            return resultado;
        }
    }
}