using System.Collections.ObjectModel;
using System.IO;
using System.IO.Pipes;
using System.Text.Json;
using System.Windows;

namespace App2_Procesamiento
{
    public partial class MainWindow : Window
    {
        // Mismo nombre que en la App 1
        private const string NombreTuberia = "EscapeRoomsPipe";

        // Archivo donde guardamos el registro
        private const string RutaRegistro = "registro_peticiones.json";

        // Lista de peticiones que sale en el DataGrid
        private ObservableCollection<PeticionRegistro> peticiones = new ObservableCollection<PeticionRegistro>();

        public MainWindow()
        {
            InitializeComponent();

            dgPeticiones.ItemsSource = peticiones;
            CargarRegistro();

            // El servidor va en otro hilo para que no se congele la ventana
            Task.Run(EscucharPipe);
        }

        // Carga las peticiones guardadas en el JSON
        private void CargarRegistro()
        {
            try
            {
                if (!File.Exists(RutaRegistro))
                {
                    txtEstado.Text = "Esperando peticiones...";
                    return;
                }

                string json = File.ReadAllText(RutaRegistro);
                List<PeticionRegistro>? lista = JsonSerializer.Deserialize<List<PeticionRegistro>>(json);
                if (lista != null)
                {
                    foreach (PeticionRegistro peticion in lista)
                    {
                        peticiones.Add(peticion);
                    }
                }
                txtEstado.Text = "Cargadas " + peticiones.Count + " peticiones. Esperando peticiones...";
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido cargar el registro: " + ex.Message);
            }
        }

        // Guarda las peticiones en el JSON
        private void GuardarRegistro()
        {
            try
            {
                JsonSerializerOptions opciones = new JsonSerializerOptions();
                opciones.WriteIndented = true;

                string json = JsonSerializer.Serialize(peticiones, opciones);
                File.WriteAllText(RutaRegistro, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido guardar el registro: " + ex.Message);
            }
        }

        // Servidor de la tuberia, esta siempre esperando peticiones
        private async Task EscucharPipe()
        {
            while (true)
            {
                // Crear la tuberia
                NamedPipeServerStream servidor;
                try
                {
                    servidor = new NamedPipeServerStream(NombreTuberia, PipeDirection.InOut);
                }
                catch (IOException)
                {
                    // Pasa si la App 2 esta abierta dos veces
                    await Dispatcher.InvokeAsync(() =>
                    {
                        txtEstado.Text = "No se puede abrir la tubería. ¿Tienes la App 2 abierta dos veces?";
                    });
                    await Task.Delay(2000);
                    continue;
                }

                PeticionRegistro registro = new PeticionRegistro();
                registro.TipoOperacion = "Cálculo de puntuación";

                try
                {
                    using (servidor)
                    {
                        // Esperar a que se conecte la App 1
                        servidor.WaitForConnection();
                        registro.FechaHoraRecepcion = DateTime.Now;

                        await Dispatcher.InvokeAsync(() =>
                        {
                            txtEstado.Text = "Petición recibida, procesando...";
                        });

                        StreamReader lector = new StreamReader(servidor);
                        StreamWriter escritor = new StreamWriter(servidor);
                        escritor.AutoFlush = true;

                        // Leer el JSON
                        string? json = lector.ReadLine();
                        registro.JsonRecibido = json;

                        // Procesar
                        Respuesta respuesta = ProcesarMensaje(json);

                        // Enviar la respuesta
                        escritor.WriteLine(JsonSerializer.Serialize(respuesta));
                        servidor.WaitForPipeDrain();

                        // Guardar los datos en el registro
                        registro.IdPeticion = respuesta.IdSolicitud;
                        registro.EstadoFinal = respuesta.Estado;
                        registro.CampoError = respuesta.CampoError;
                        registro.Puntuacion = respuesta.Puntuacion;
                        registro.Clasificacion = respuesta.Clasificacion;
                        if (respuesta.Estado == "Error técnico")
                        {
                            registro.ErrorTecnico = respuesta.Detalle;
                        }
                        else
                        {
                            registro.Detalle = respuesta.Detalle;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Por ejemplo si se cierra la App 1 a mitad
                    registro.EstadoFinal = "Error técnico";
                    registro.ErrorTecnico = ex.Message;
                }

                if (registro.IdPeticion == "")
                {
                    registro.IdPeticion = "(sin identificador)";
                }

                // Añadir al DataGrid con el Dispatcher porque estamos en otro hilo
                await Dispatcher.InvokeAsync(() =>
                {
                    peticiones.Add(registro);
                    GuardarRegistro();
                    txtEstado.Text = "Última petición: " + registro.IdPeticion + " - " + registro.EstadoFinal + ". Esperando peticiones...";
                });
            }
        }

        // Pasar el JSON a objeto
        private Respuesta ProcesarMensaje(string? json)
        {
            Respuesta respuesta = new Respuesta();

            if (json == null || json.Trim() == "")
            {
                return ErrorValidacion(respuesta, "solicitud", "No se ha recibido ningún dato");
            }

            try
            {
                Solicitud? solicitud = JsonSerializer.Deserialize<Solicitud>(json);
                if (solicitud == null)
                {
                    return ErrorValidacion(respuesta, "solicitud", "El JSON recibido está vacío");
                }
                return Procesar(solicitud);
            }
            catch (JsonException ex)
            {
                // JSON mal escrito
                respuesta.Estado = "Error técnico";
                respuesta.Detalle = ex.Message;
                return respuesta;
            }
        }

        // Validar los datos y calcular la puntuacion
        private Respuesta Procesar(Solicitud solicitud)
        {
            Respuesta respuesta = new Respuesta();
            respuesta.IdSolicitud = solicitud.IdSolicitud;

            // Validaciones
            if (solicitud.IdSolicitud == "")
            {
                return ErrorValidacion(respuesta, "idSolicitud", "El identificador de la solicitud es obligatorio");
            }
            if (solicitud.Reserva.Valida == false)
            {
                return ErrorValidacion(respuesta, "reserva.valida", "La reserva no es válida (no está pagada)");
            }
            if (solicitud.Reserva.NumJugadores <= 0)
            {
                return ErrorValidacion(respuesta, "reserva.numJugadores", "El número de jugadores debe ser mayor que 0");
            }
            if (solicitud.Reserva.NumJugadores < solicitud.Reserva.MinJugadores || solicitud.Reserva.NumJugadores > solicitud.Reserva.MaxJugadores)
            {
                return ErrorValidacion(respuesta, "reserva.numJugadores", "El número de jugadores no está entre el mínimo y el máximo de la sala");
            }
            if (solicitud.Partida.DuracionMaxMin <= 0)
            {
                return ErrorValidacion(respuesta, "partida.duracionMaxMin", "La duración máxima debe ser mayor que 0");
            }
            if (solicitud.Partida.TiempoSegundos <= 0)
            {
                return ErrorValidacion(respuesta, "partida.tiempoSegundos", "El tiempo debe ser mayor que 0");
            }
            if (solicitud.Partida.TiempoSegundos > solicitud.Partida.DuracionMaxMin * 60)
            {
                return ErrorValidacion(respuesta, "partida.tiempoSegundos", "El tiempo supera la duración máxima de la sala");
            }
            if (solicitud.Partida.PistasUsadas < 0)
            {
                return ErrorValidacion(respuesta, "partida.pistasUsadas", "Las pistas usadas no pueden ser negativas");
            }

            // Puntuacion: 1000 puntos, menos hasta 200 por el tiempo y 20 por cada pista
            int tiempoMaximo = solicitud.Partida.DuracionMaxMin * 60;
            int puntosTiempo = solicitud.Partida.TiempoSegundos * 200 / tiempoMaximo;
            int puntosPistas = solicitud.Partida.PistasUsadas * 20;
            int puntuacion = 1000 - puntosTiempo - puntosPistas;
            if (puntuacion < 0)
            {
                puntuacion = 0;
            }

            // Clasificacion segun los puntos
            string clasificacion;
            if (puntuacion >= 750)
            {
                clasificacion = "Excelente";
            }
            else if (puntuacion >= 500)
            {
                clasificacion = "Normal";
            }
            else
            {
                clasificacion = "Mejorable";
            }

            respuesta.Estado = "Procesada correctamente";
            respuesta.Puntuacion = puntuacion;
            respuesta.Clasificacion = clasificacion;
            return respuesta;
        }

        // Respuesta cuando un dato no es correcto
        private Respuesta ErrorValidacion(Respuesta respuesta, string campoError, string detalle)
        {
            respuesta.Estado = "Error de validación";
            respuesta.CampoError = campoError;
            respuesta.Detalle = detalle;
            return respuesta;
        }

        private void VerDetalle_Click(object sender, RoutedEventArgs e)
        {
            AbrirDetalle();
        }

        // Doble clic tambien abre el detalle
        private void dgPeticiones_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            AbrirDetalle();
        }

        // Abrir la ventana de detalle de la peticion seleccionada
        private void AbrirDetalle()
        {
            if (dgPeticiones.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una petición de la tabla.");
                return;
            }
            PeticionRegistro seleccionada = (PeticionRegistro)dgPeticiones.SelectedItem;

            DetallePeticionWindow ventana = new DetallePeticionWindow(seleccionada);
            ventana.Owner = this;
            ventana.ShowDialog();
        }

        private void AcercaDe_Click(object sender, RoutedEventArgs e)
        {
            AcercaDeWindow ventana = new AcercaDeWindow();
            ventana.Owner = this;
            ventana.ShowDialog();
        }

        private void Salir_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
