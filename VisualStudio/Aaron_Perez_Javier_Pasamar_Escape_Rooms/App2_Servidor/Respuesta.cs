using System.Text.Json.Serialization;

namespace App2_Procesamiento
{
    // JSON que devolvemos a la App 1
    public class Respuesta
    {
        [JsonPropertyName("idSolicitud")]
        public string IdSolicitud { get; set; } = "";

        // "Procesada correctamente", "Error de validación" o "Error técnico"
        [JsonPropertyName("estado")]
        public string Estado { get; set; } = "";

        // Campo que no es correcto
        [JsonPropertyName("campoError")]
        public string? CampoError { get; set; }

        [JsonPropertyName("detalle")]
        public string? Detalle { get; set; }

        [JsonPropertyName("puntuacion")]
        public int? Puntuacion { get; set; }

        [JsonPropertyName("clasificacion")]
        public string? Clasificacion { get; set; }
    }
}
