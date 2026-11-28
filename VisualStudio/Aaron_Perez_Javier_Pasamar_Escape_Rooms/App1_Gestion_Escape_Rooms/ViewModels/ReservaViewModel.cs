using App1_Gestion_Escape_Rooms.Data;
using App1_Gestion_Escape_Rooms.Models;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace App1_Gestion_Escape_Rooms.ViewModels
{
    public class ReservaViewModel : ViewModelBase
    {
        private GenericRepository<Reserva> _repoReservas = null!;
        private GenericRepository<Cliente> _repoClientes = null!;
        private GenericRepository<Sala> _repoSalas = null!;

        public ObservableCollection<Reserva> Reservas { get; set; } = new ObservableCollection<Reserva>();

        // Para los ComboBox de cliente y sala
        public ObservableCollection<Cliente> Clientes { get; set; } = new ObservableCollection<Cliente>();
        public ObservableCollection<Sala> Salas { get; set; } = new ObservableCollection<Sala>();

        private Reserva? _reservaSeleccionada;
        public Reserva? ReservaSeleccionada
        {
            get => _reservaSeleccionada;
            set
            {
                _reservaSeleccionada = value;
                OnPropertyChanged(nameof(ReservaSeleccionada));

                // Separar la fecha y la hora (el DatePicker solo tiene el dia)
                if (value != null && value.IdReserva != 0)
                {
                    Fecha = value.FechaHora.Date;
                    Hora = value.FechaHora.ToString("HH:mm");
                }
                else
                {
                    Fecha = null;
                    Hora = "";
                }
            }
        }

        private DateTime? _fecha;
        public DateTime? Fecha
        {
            get => _fecha;
            set
            {
                _fecha = value;
                OnPropertyChanged(nameof(Fecha));
            }
        }

        private string _hora = "";
        public string Hora
        {
            get => _hora;
            set
            {
                _hora = value;
                OnPropertyChanged(nameof(Hora));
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

        public ICommand NuevoCommand { get; }
        public ICommand GuardarCommand { get; }
        public ICommand EliminarCommand { get; }
        public ICommand CargarCommand { get; }

        public ReservaViewModel()
        {
            NuevoCommand = new RelayCommand(_ => NuevaReserva());
            GuardarCommand = new RelayCommand(_ => GuardarReserva(), _ => ReservaSeleccionada != null);
            EliminarCommand = new RelayCommand(_ => EliminarReserva(), _ => ReservaSeleccionada != null && ReservaSeleccionada.IdReserva != 0);
            CargarCommand = new RelayCommand(_ => CargarReservas());

            CargarReservas();
        }

        // Cargar los datos de la base de datos
        private void CargarReservas()
        {
            try
            {
                // Mismo contexto para que salgan los nombres del cliente y la sala
                EscapeRoomsContext contexto = new EscapeRoomsContext();
                _repoReservas = new GenericRepository<Reserva>(contexto);
                _repoClientes = new GenericRepository<Cliente>(contexto);
                _repoSalas = new GenericRepository<Sala>(contexto);

                Clientes = _repoClientes.GetAll();
                Salas = _repoSalas.GetAll();
                Reservas = _repoReservas.GetAll();
                OnPropertyChanged(nameof(Clientes));
                OnPropertyChanged(nameof(Salas));
                OnPropertyChanged(nameof(Reservas));
                ReservaSeleccionada = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las reservas: " + ex.Message);
            }
        }

        // Boton Nuevo: deja el formulario vacio
        private void NuevaReserva()
        {
            ReservaSeleccionada = new Reserva { NumJugadores = 2 };
            Fecha = DateTime.Today;
            Hora = "18:00";
            Mensaje = "Rellena los datos de la nueva reserva y pulsa Guardar.";
        }

        // Boton Guardar: inserta si es nuevo o modifica si ya existe
        private void GuardarReserva()
        {
            if (ReservaSeleccionada == null)
            {
                return;
            }

            if (!ValidarReserva(ReservaSeleccionada))
            {
                return;
            }

            try
            {
                if (ReservaSeleccionada.IdReserva == 0)
                {
                    _repoReservas.Add(ReservaSeleccionada);
                    Mensaje = "Reserva insertada correctamente.";
                }
                else
                {
                    _repoReservas.Update(ReservaSeleccionada);
                    Mensaje = "Reserva modificada correctamente.";
                }
                CargarReservas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        // Comprobar los datos antes de guardar
        private bool ValidarReserva(Reserva reserva)
        {
            if (Fecha == null)
            {
                MessageBox.Show("Elige una fecha.");
                return false;
            }

            TimeSpan hora;
            if (!TimeSpan.TryParse(Hora, out hora) || hora.TotalHours >= 24)
            {
                MessageBox.Show("La hora no es correcta. Escríbela así: 18:30");
                return false;
            }

            if (reserva.ClienteIdCliente == 0)
            {
                MessageBox.Show("Elige un cliente.");
                return false;
            }

            // Buscar la sala para comprobar los jugadores
            Sala? sala = null;
            foreach (Sala s in Salas)
            {
                if (s.IdSala == reserva.SalaIdSala)
                {
                    sala = s;
                }
            }
            if (sala == null)
            {
                MessageBox.Show("Elige una sala.");
                return false;
            }

            if (reserva.NumJugadores < sala.MinJugadores || reserva.NumJugadores > sala.MaxJugadores)
            {
                MessageBox.Show("En la sala " + sala.Nombre + " pueden jugar entre " + sala.MinJugadores + " y " + sala.MaxJugadores + " jugadores.");
                return false;
            }

            DateTime fechaHora = Fecha.Value.Date + hora;

            // No se puede reservar en el pasado
            if (reserva.IdReserva == 0 && fechaHora < DateTime.Now)
            {
                MessageBox.Show("No se puede hacer una reserva para una fecha que ya ha pasado.");
                return false;
            }

            // Comprobar que la sala no esta ocupada a esa hora
            foreach (Reserva otra in Reservas)
            {
                if (otra != reserva && otra.SalaIdSala == reserva.SalaIdSala && otra.FechaHora == fechaHora)
                {
                    MessageBox.Show("Esa sala ya está reservada ese día a esa hora.");
                    return false;
                }
            }

            reserva.FechaHora = fechaHora;
            return true;
        }

        // Boton Eliminar
        private void EliminarReserva()
        {
            if (ReservaSeleccionada == null)
            {
                return;
            }

            // Se borran tambien sus resultados (ON DELETE CASCADE)
            MessageBoxResult respuesta = MessageBox.Show(
                "Se eliminará la reserva " + ReservaSeleccionada.IdReserva + " y sus resultados. ¿Continuar?",
                "Eliminar reserva", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (respuesta != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repoReservas.Delete(ReservaSeleccionada);
                CargarReservas();
                Mensaje = "Reserva eliminada.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }
    }
}
