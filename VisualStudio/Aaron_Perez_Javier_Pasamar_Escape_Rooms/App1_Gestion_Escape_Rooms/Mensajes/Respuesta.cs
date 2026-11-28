using System.Text.Json.Serialization;

namespace App1_Gestion_Escape_Rooms.Mensajes
{
    // JSON que recibimos de la App 2
    public class Respuesta
    {
        [JsonPropertyName("idSolicitud")]
        public string IdSolicitud { get; set; } = "";

        [JsonPropertyName("estado")]
        public string Estado { get; set; } = "";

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
