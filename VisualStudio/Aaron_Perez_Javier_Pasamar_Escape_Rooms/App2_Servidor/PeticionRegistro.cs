namespace App2_Procesamiento
{
    // Una peticion del registro
    public class PeticionRegistro
    {
        public string IdPeticion { get; set; } = "";
        public DateTime FechaHoraRecepcion { get; set; }
        public string TipoOperacion { get; set; } = "";

        // Si ha ido bien o ha habido error
        public string EstadoFinal { get; set; } = "";

        // Error tecnico (excepciones)
        public string? ErrorTecnico { get; set; }

        // Campo que falla y por que
        public string? CampoError { get; set; }
        public string? Detalle { get; set; }

        public int? Puntuacion { get; set; }
        public string? Clasificacion { get; set; }

        // JSON que ha llegado
        public string? JsonRecibido { get; set; }
    }
}
