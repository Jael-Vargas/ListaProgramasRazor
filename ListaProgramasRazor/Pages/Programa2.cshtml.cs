using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ListaProgramasRazor.Pages
{
    public class Programa2Model : PageModel
    {
        // El alfabeto de 25 letras definido en el ejercicio (sin W ni Ñ)
        private static readonly string Alfabeto = "ABCDEFGHIJKLMNOPQRSTUVXYZ";

        [BindProperty]
        public string Mensaje { get; set; }

        [BindProperty]
        public int Desplazamiento { get; set; }

        [BindProperty]
        public string Operacion { get; set; } // "codificar" o "decodificar"

        public string Resultado { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (string.IsNullOrEmpty(Mensaje) || Desplazamiento < 0)
            {
                Resultado = "Por favor, introduce un mensaje válido y un número positivo.";
                return;
            }

            string mensajeUpper = Mensaje.ToUpper();
            string resultadoTexto = "";
            int totalLetras = Alfabeto.Length; // Es igual a 25

            foreach (char caracter in mensajeUpper)
            {
                int indiceActual = Alfabeto.IndexOf(caracter);

                if (indiceActual != -1)
                {
                    int nuevoIndice;

                    if (Operacion == "codificar")
                    {
                        // Fórmula de rotación hacia la derecha
                        nuevoIndice = (indiceActual + Desplazamiento) % totalLetras;
                    }
                    else
                    {
                        // Fórmula de rotación hacia la izquierda (asegurando valores positivos)
                        nuevoIndice = (indiceActual - (Desplazamiento % totalLetras) + totalLetras) % totalLetras;
                    }

                    resultadoTexto += Alfabeto[nuevoIndice];
                }
                else
                {
                    // Si es un espacio o un caracter especial, se mantiene igual
                    resultadoTexto += caracter;
                }
            }

            Resultado = resultadoTexto;
        }
    }
}