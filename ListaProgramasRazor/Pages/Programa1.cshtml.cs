using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ListaProgramasRazor.Pages
{
    public class Program1Model : PageModel
    {
        // El atributo [BindProperty] permite que los datos del formulario web se vinculen directamente a estas variables
        [BindProperty]
        public double? Peso { get; set; }

        [BindProperty]
        public double? Altura { get; set; }

        public double? IMC { get; set; }
        public string Clasificacion { get; set; }
        public string RecomendacionImagen { get; set; }
        public string RecomendacionTexto { get; set; }

        public void OnGet()
        {
            // Se ejecuta cuando el usuario entra a la página por primera vez
        }

        public void OnPost()
        {
            // Se ejecuta cuando el usuario presiona el botón de enviar (Submit)
            if (Peso.HasValue && Altura.HasValue && Altura.Value > 0)
            {
                // Calcular IMC: peso / altura al cuadrado
                IMC = Peso.Value / (Altura.Value * Altura.Value);
                IMC = Math.Round(IMC.Value, 2); // Redondear a 2 decimales

                // Determinar clasificación y recomendaciones según la tabla
                if (IMC < 18)
                {
                    Clasificacion = "Peso Bajo";
                    RecomendacionTexto = "Es importante mantener una dieta balanceada y consultar a un nutricionista para alcanzar un peso saludable.";
                    RecomendacionImagen = "https://images.unsplash.com/photo-1498837167922-ddd27525d352?w=500"; // Imagen de ejemplo (puedes cambiarla)
                }
                else if (IMC >= 18 && IMC < 25)
                {
                    Clasificacion = "Peso Normal";
                    RecomendacionTexto = "¡Excelente! Te encuentras en un rango saludable. Continúa con tus buenos hábitos alimenticios y ejercicio diario.";
                    RecomendacionImagen = "https://images.unsplash.com/photo-1517838277536-f5f99be501cd?w=500";
                }
                else if (IMC >= 25 && IMC < 27)
                {
                    Clasificacion = "Sobrepeso";
                    RecomendacionTexto = "Considera moderar el consumo de calorías y aumentar la actividad física para evitar transicionar a la obesidad.";
                    RecomendacionImagen = "https://images.unsplash.com/photo-1571019613454-1cb2f99b2d8b?w=500";
                }
                else if (IMC >= 27 && IMC < 30)
                {
                    Clasificacion = "Obesidad Grado I";
                    RecomendacionTexto = "Se recomienda realizar cambios significativos en el estilo de vida y acudir con un profesional de la salud.";
                    RecomendacionImagen = "https://images.unsplash.com/photo-1505576399279-565b52d4ac71?w=500";
                }
                else if (IMC >= 30 && IMC < 40)
                {
                    Clasificacion = "Obesidad Grado II";
                    RecomendacionTexto = "Es altamente recomendable un seguimiento médico integral para diseñar un plan de alimentación y ejercicio seguro.";
                    RecomendacionImagen = "https://images.unsplash.com/photo-1506126613408-eca07ce68773?w=500";
                }
                else // Mayor o igual a 40
                {
                    Clasificacion = "Obesidad Grado III";
                    RecomendacionTexto = "Alerta de salud. Es crucial buscar intervención médica y especializada para evaluar opciones de tratamiento.";
                    RecomendacionImagen = "https://images.unsplash.com/photo-1527613426441-4da17471b66d?w=500";
                }
            }
        }
    }
}