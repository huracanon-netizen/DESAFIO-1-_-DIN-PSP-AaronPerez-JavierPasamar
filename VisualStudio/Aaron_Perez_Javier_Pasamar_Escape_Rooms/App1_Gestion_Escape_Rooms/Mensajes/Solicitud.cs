using System.Text.Json.Serialization;

namespace App1_Gestion_Escape_Rooms.Mensajes
{
    // JSON que enviamos a la App 2
    public class Solicitud
    {
        [JsonPropertyName("idSolicitud")]
        public string IdSolicitud { get; set; } = "";

        [JsonPropertyName("reserva")]
        public ReservaDatos Reserva { get; set; } = new ReservaDatos();

        [JsonPropertyName("partida")]
        public PartidaDatos Partida { get; set; } = new PartidaDatos();
    }

    // Datos de la reserva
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

        // true si la reserva esta pagada
        [JsonPropertyName("valida")]
        public bool Valida { get; set; }
    }

    // Datos de la partida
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
