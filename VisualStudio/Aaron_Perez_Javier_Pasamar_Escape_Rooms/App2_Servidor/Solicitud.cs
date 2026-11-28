using System.Text.Json.Serialization;

namespace App2_Procesamiento
{
    // JSON que recibimos de la App 1
    public class Solicitud
    {
        [JsonPropertyName("idSolicitud")]
        public string IdSolicitud { get; set; } = "";

        [JsonPropertyName("reserva")]
        public ReservaDatos Reserva { get; set; } = new ReservaDatos();

        [JsonPropertyName("partida")]
        public PartidaDatos Partida { get; set; } = new PartidaDatos();
    }

    public class ReservaDatos
    {
        [JsonPropertyName("idReserva")]
        public int IdReserva { get; set; }

        [JsonPropertyName("sala")]
        public string Sala { get; set; } = "";

        [JsonPropertyName("numJugadores")]
        public int NumJugadores { get; set; }

        [JsonPropertyName("minJugadores")]
        public int MinJugadores { get; set; }

        [JsonPropertyName("maxJugadores")]
        public int MaxJugadores { get; set; }

        [JsonPropertyName("valida")]
        public bool Valida { get; set; }
    }

    public class PartidaDatos
    {
        [JsonPropertyName("tiempoSegundos")]
        public int TiempoSegundos { get; set; }

        [JsonPropertyName("duracionMaxMin")]
        public int DuracionMaxMin { get; set; }

        [JsonPropertyName("pistasUsadas")]
        public int PistasUsadas { get; set; }
    }
}
