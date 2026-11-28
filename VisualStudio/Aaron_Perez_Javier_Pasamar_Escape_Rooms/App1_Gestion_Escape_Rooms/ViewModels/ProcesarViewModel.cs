using App1_Gestion_Escape_Rooms.Data;
using App1_Gestion_Escape_Rooms.Mensajes;
using App1_Gestion_Escape_Rooms.Models;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Pipes;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;

namespace App1_Gestion_Escape_Rooms.ViewModels
{
    // Enviar la partida a la App 2 y guardar el resultado
    public class ProcesarViewModel : ViewModelBase
    {
        // Mismo nombre que en la App 2
        private const string NombreTuberia = "EscapeRoomsPipe";

        private GenericRepository<Reserva> _repoReservas = null!;
        private GenericRepository<Resultado> _repoResultados = null!;

        public ObservableCollection<Reserva> Reservas { get; set; } = new ObservableCollection<Reserva>();

        private Reserva? _reservaSeleccionada;
        public Reserva? ReservaSeleccionada
        {
            get => _reservaSeleccionada;
            set
            {
                _reservaSeleccionada = value;
                OnPropertyChanged(nameof(ReservaSeleccionada));
            }
        }

        private string _tiempoMinutos = "";
        public string TiempoMinutos
        {
            get => _tiempoMinutos;
            set
            {
                _tiempoMinutos = value;
                OnPropertyChanged(nameof(TiempoMinutos));
            }
        }

        private string _pistas = "";
        public string Pistas
        {
            get => _pistas;
            set
            {
                _pistas = value;
                OnPropertyChanged(nameof(Pistas));
            }
        }

        // Para no enviar dos veces a la vez
        private bool _enviando = false;
        public bool Enviando
        {
            get => _enviando;
            set
            {
                _enviando = value;
                OnPropertyChanged(nameof(Enviando));
            }
        }

        private string _mensaje = "";
        public string Mensaje
        {
            get => _mensaje;
            set
            {
                _mensaje = value;
                OnPropertyChanged(nameof(Mensaje));
            }
        }

        // JSON enviado y recibido
        private string _jsonEnviado = "";
        public string JsonEnviado
        {
            get => _jsonEnviado;
            set
            {
                _jsonEnviado = value;
                OnPropertyChanged(nameof(JsonEnviado));
            }
        }

        private string _jsonRecibido = "";
        public string JsonRecibido
        {
            get => _jsonRecibido;
            set
            {
                _jsonRecibido = value;
                OnPropertyChanged(nameof(JsonRecibido));
            }
        }

        public ICommand EnviarCommand { get; }
        public ICommand CargarCommand { get; }

        public ProcesarViewModel()
        {
            EnviarCommand = new RelayCommand(_ => EnviarSolicitud(), _ => ReservaSeleccionada != null);
            CargarCommand = new RelayCommand(_ => CargarReservas());

            CargarReservas();
        }

        private void CargarReservas()
        {
            try
            {
                EscapeRoomsContext contexto = new EscapeRoomsContext();
                _repoReservas = new GenericRepository<Reserva>(contexto);
                _repoResultados = new GenericRepository<Resultado>(contexto);

                // Cargar clientes y salas para que salgan sus nombres
                contexto.Clientes.ToList();
                contexto.Salas.ToList();
                Reservas = _repoReservas.GetAll();
                OnPropertyChanged(nameof(Reservas));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las reservas: " + ex.Message);
            }
        }

        // Crear el id: SOL-2026-001, SOL-2026-002...
        private static int ultimoNumero = 0;
        private string GenerarIdSolicitud()
        {
            foreach (Resultado resultado in _repoResultados.GetAll())
            {
                int numero;
                string parteNumero = resultado.IdSolicitud.Substring(resultado.IdSolicitud.LastIndexOf('-') + 1);
                if (int.TryParse(parteNumero, out numero) && numero > ultimoNumero)
                {
                    ultimoNumero = numero;
                }
            }
            ultimoNumero++;
            return "SOL-" + DateTime.Now.Year + "-" + ultimoNumero.ToString("000");
        }

        private async void EnviarSolicitud()
        {
            if (ReservaSeleccionada == null)
            {
                return;
            }

            // Si ya se esta enviando no hacemos nada
            if (Enviando)
            {
                MessageBox.Show("Espera a que llegue la respuesta de la App 2.");
                return;
            }

            int minutos;
            int pistas;
            if (!int.TryParse(TiempoMinutos, out minutos) || !int.TryParse(Pistas, out pistas))
            {
                MessageBox.Show("El tiempo (en minutos) y las pistas tienen que ser números enteros.");
                return;
            }

            // Rellenar la solicitud
            Solicitud solicitud = new Solicitud();
            solicitud.IdSolicitud = GenerarIdSolicitud();
            solicitud.Reserva.IdReserva = ReservaSeleccionada.IdReserva;
            solicitud.Reserva.Sala = ReservaSeleccionada.SalaIdSalaNavigation.Nombre;
            solicitud.Reserva.NumJugadores = ReservaSeleccionada.NumJugadores;
            solicitud.Reserva.MinJugadores = ReservaSeleccionada.SalaIdSalaNavigation.MinJugadores;
            solicitud.Reserva.MaxJugadores = ReservaSeleccionada.SalaIdSalaNavigation.MaxJugadores;
            solicitud.Reserva.Valida = ReservaSeleccionada.Pagada;
            solicitud.Partida.TiempoSegundos = minutos * 60;
            solicitud.Partida.DuracionMaxMin = ReservaSeleccionada.SalaIdSalaNavigation.DuracionMaxMin;
            solicitud.Partida.PistasUsadas = pistas;

            string jsonSolicitud = JsonSerializer.Serialize(solicitud);
            JsonEnviado = jsonSolicitud;
            JsonRecibido = "";

            try
            {
                Enviando = true;
                Mensaje = "Enviando " + solicitud.IdSolicitud + " a la App 2...";

                // Enviar en otro hilo para que no se congele la ventana
                string? jsonRespuesta = await Task.Run(() => EnviarPorPipe(jsonSolicitud));

                if (jsonRespuesta == null || jsonRespuesta == "")
                {
                    Mensaje = "La App 2 no ha devuelto ninguna respuesta.";
                    return;
                }
                JsonRecibido = jsonRespuesta;

                Respuesta? respuesta = JsonSerializer.Deserialize<Respuesta>(jsonRespuesta);
                if (respuesta == null)
                {
                    Mensaje = "La respuesta recibida está vacía.";
                    return;
                }

                // Si es un error tecnico no se guarda (no hay datos que guardar)
                if (respuesta.Estado == "Error técnico")
                {
                    Mensaje = "Error técnico en la App 2.";
                    MessageBox.Show("Error técnico: " + respuesta.Detalle);
                    return;
                }

                // Guardar el resultado en la base de datos (tambien si hay error de validacion)
                Resultado resultado = new Resultado();
                resultado.IdSolicitud = respuesta.IdSolicitud;
                resultado.TiempoSegundos = solicitud.Partida.TiempoSegundos;
                resultado.PistasUsadas = pistas;
                resultado.Puntuacion = respuesta.Puntuacion;
                resultado.Clasificacion = respuesta.Clasificacion;
                resultado.Estado = respuesta.Estado;
                resultado.FechaProceso = DateTime.Now;
                resultado.ReservaIdReserva = ReservaSeleccionada.IdReserva;
                _repoResultados.Add(resultado);

                if (respuesta.Estado != "Procesada correctamente")
                {
                    Mensaje = respuesta.IdSolicitud + ": " + respuesta.Estado;
                    MessageBox.Show(respuesta.Estado + "\nCampo: " + respuesta.CampoError + "\n" + respuesta.Detalle,
                        "Respuesta de la App 2", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                TiempoMinutos = "";
                Pistas = "";
                Mensaje = respuesta.IdSolicitud + ": " + respuesta.Puntuacion + " puntos (" + respuesta.Clasificacion + "). Guardado en la base de datos.";
            }
            catch (TimeoutException)
            {
                Mensaje = "No se ha podido conectar con la App 2.";
                MessageBox.Show("No se ha podido conectar con la App 2. Comprueba que está abierta.");
            }
            catch (Exception ex)
            {
                Mensaje = "Error al procesar la solicitud.";
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                Enviando = false;
            }
        }

        // Conectar con la App 2, enviar el JSON y leer la respuesta
        private string? EnviarPorPipe(string jsonSolicitud)
        {
            using (NamedPipeClientStream cliente = new NamedPipeClientStream(".", NombreTuberia, PipeDirection.InOut))
            {
                // Si no conecta en 3 segundos da error
                cliente.Connect(3000);

                StreamReader lector = new StreamReader(cliente);
                StreamWriter escritor = new StreamWriter(cliente);
                escritor.AutoFlush = true;

                escritor.WriteLine(jsonSolicitud);
                return lector.ReadLine();
            }
        }
    }
}
