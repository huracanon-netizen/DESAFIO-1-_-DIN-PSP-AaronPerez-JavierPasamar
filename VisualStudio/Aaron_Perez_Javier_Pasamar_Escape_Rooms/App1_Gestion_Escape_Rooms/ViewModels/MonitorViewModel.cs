using App1_Gestion_Escape_Rooms.Data;
using App1_Gestion_Escape_Rooms.Models;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace App1_Gestion_Escape_Rooms.ViewModels
{
    // Monitores y sus salas (relacion N:N)
    public class MonitorViewModel : ViewModelBase
    {
        private GenericRepository<Models.Monitor> _repoMonitores = null!;
        private GenericRepository<Sala> _repoSalas = null!;
        private GenericRepository<MonitorHasSala> _repoAsignaciones = null!;

        public ObservableCollection<Models.Monitor> Monitores { get; set; } = new ObservableCollection<Models.Monitor>();
        public ObservableCollection<Sala> Salas { get; set; } = new ObservableCollection<Sala>();

        // Salas del monitor seleccionado (ListBox)
        public ObservableCollection<MonitorHasSala> SalasDelMonitor { get; set; } = new ObservableCollection<MonitorHasSala>();

        // Niveles para el ComboBox
        public List<string> Niveles { get; set; } = new List<string> { "Basico", "Intermedio", "Experto" };

        private Models.Monitor? _monitorSeleccionado;
        public Models.Monitor? MonitorSeleccionado
        {
            get => _monitorSeleccionado;
            set
            {
                _monitorSeleccionado = value;
                OnPropertyChanged(nameof(MonitorSeleccionado));
                CargarSalasDelMonitor();
            }
        }

        // Sala seleccionada en el ListBox
        private MonitorHasSala? _asignacionSeleccionada;
        public MonitorHasSala? AsignacionSeleccionada
        {
            get => _asignacionSeleccionada;
            set
            {
                _asignacionSeleccionada = value;
                OnPropertyChanged(nameof(AsignacionSeleccionada));
            }
        }

        // Datos para asignar una sala
        private Sala? _salaParaAsignar;
        public Sala? SalaParaAsignar
        {
            get => _salaParaAsignar;
            set
            {
                _salaParaAsignar = value;
                OnPropertyChanged(nameof(SalaParaAsignar));
            }
        }

        private string _nivel = "Basico";
        public string Nivel
        {
            get => _nivel;
            set
            {
                _nivel = value;
                OnPropertyChanged(nameof(Nivel));
            }
        }

        private DateTime? _fechaAlta = DateTime.Today;
        public DateTime? FechaAlta
        {
            get => _fechaAlta;
            set
            {
                _fechaAlta = value;
                OnPropertyChanged(nameof(FechaAlta));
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
        public ICommand AsignarSalaCommand { get; }
        public ICommand QuitarSalaCommand { get; }

        public MonitorViewModel()
        {
            NuevoCommand = new RelayCommand(_ => NuevoMonitor());
            GuardarCommand = new RelayCommand(_ => GuardarMonitor(), _ => MonitorSeleccionado != null);
            EliminarCommand = new RelayCommand(_ => EliminarMonitor(), _ => MonitorSeleccionado != null && MonitorSeleccionado.IdMonitor != 0);
            CargarCommand = new RelayCommand(_ => CargarMonitores());
            AsignarSalaCommand = new RelayCommand(_ => AsignarSala(), _ => MonitorSeleccionado != null && MonitorSeleccionado.IdMonitor != 0 && SalaParaAsignar != null);
            QuitarSalaCommand = new RelayCommand(_ => QuitarSala(), _ => AsignacionSeleccionada != null);

            CargarMonitores();
        }

        // Cargar los datos de la base de datos
        private void CargarMonitores()
        {
            try
            {
                EscapeRoomsContext contexto = new EscapeRoomsContext();
                _repoMonitores = new GenericRepository<Models.Monitor>(contexto);
                _repoSalas = new GenericRepository<Sala>(contexto);
                _repoAsignaciones = new GenericRepository<MonitorHasSala>(contexto);

                Salas = _repoSalas.GetAll();
                Monitores = _repoMonitores.GetAll();
                // Cargar las asignaciones para que cada monitor tenga sus salas
                _repoAsignaciones.GetAll();

                OnPropertyChanged(nameof(Salas));
                OnPropertyChanged(nameof(Monitores));
                MonitorSeleccionado = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los monitores: " + ex.Message);
            }
        }

        // Rellenar el ListBox con las salas del monitor
        private void CargarSalasDelMonitor()
        {
            SalasDelMonitor.Clear();
            if (MonitorSeleccionado == null)
            {
                return;
            }
            foreach (MonitorHasSala asignacion in MonitorSeleccionado.MonitorHasSalas)
            {
                SalasDelMonitor.Add(asignacion);
            }
        }

        // Boton Nuevo: deja el formulario vacio
        private void NuevoMonitor()
        {
            MonitorSeleccionado = new Models.Monitor { Activo = true };
            Mensaje = "Rellena los datos del nuevo monitor y pulsa Guardar.";
        }

        // Boton Guardar: inserta si es nuevo o modifica si ya existe
        private void GuardarMonitor()
        {
            if (MonitorSeleccionado == null)
            {
                return;
            }

            MonitorSeleccionado.Dni = (MonitorSeleccionado.Dni ?? "").Trim().ToUpper();
            MonitorSeleccionado.Nombre = (MonitorSeleccionado.Nombre ?? "").Trim();

            if (!DniCorrecto(MonitorSeleccionado.Dni))
            {
                MessageBox.Show("El DNI debe tener 8 números y una letra (por ejemplo 12345678A).");
                return;
            }
            if (MonitorSeleccionado.Nombre == "")
            {
                MessageBox.Show("El nombre es obligatorio.");
                return;
            }
            foreach (Models.Monitor otro in Monitores)
            {
                if (otro != MonitorSeleccionado && otro.Dni == MonitorSeleccionado.Dni)
                {
                    MessageBox.Show("Ya existe un monitor con ese DNI.");
                    return;
                }
            }

            try
            {
                if (MonitorSeleccionado.IdMonitor == 0)
                {
                    _repoMonitores.Add(MonitorSeleccionado);
                    Mensaje = "Monitor insertado. Ahora puedes asignarle salas.";
                }
                else
                {
                    _repoMonitores.Update(MonitorSeleccionado);
                    Mensaje = "Monitor modificado correctamente.";
                }
                // Lo añadimos a la lista sin recargar para que siga seleccionado
                if (!Monitores.Contains(MonitorSeleccionado))
                {
                    Monitores.Add(MonitorSeleccionado);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private bool DniCorrecto(string dni)
        {
            if (dni.Length != 9)
            {
                return false;
            }
            for (int i = 0; i < 8; i++)
            {
                if (!char.IsDigit(dni[i]))
                {
                    return false;
                }
            }
            return char.IsLetter(dni[8]);
        }

        // Boton Eliminar
        private void EliminarMonitor()
        {
            if (MonitorSeleccionado == null)
            {
                return;
            }

            // Se borran tambien sus salas asignadas (ON DELETE CASCADE)
            MessageBoxResult respuesta = MessageBox.Show(
                "Se eliminará el monitor " + MonitorSeleccionado.Nombre + " y sus salas asignadas. ¿Continuar?",
                "Eliminar monitor", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (respuesta != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repoMonitores.Delete(MonitorSeleccionado);
                CargarMonitores();
                Mensaje = "Monitor eliminado.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        // Boton Asignar sala
        private void AsignarSala()
        {
            if (MonitorSeleccionado == null || SalaParaAsignar == null)
            {
                return;
            }

            // Comprobar que no tiene ya esa sala
            foreach (MonitorHasSala asignacion in SalasDelMonitor)
            {
                if (asignacion.SalaIdSala == SalaParaAsignar.IdSala)
                {
                    MessageBox.Show("Este monitor ya tiene asignada esa sala.");
                    return;
                }
            }
            if (FechaAlta == null || FechaAlta > DateTime.Today)
            {
                MessageBox.Show("La fecha de alta no puede estar vacía ni ser posterior a hoy.");
                return;
            }

            try
            {
                MonitorHasSala nueva = new MonitorHasSala();
                nueva.MonitorIdMonitor = MonitorSeleccionado.IdMonitor;
                nueva.SalaIdSala = SalaParaAsignar.IdSala;
                nueva.NivelCertificacion = Nivel;
                nueva.FechaAlta = FechaAlta;

                _repoAsignaciones.Add(nueva);
                CargarSalasDelMonitor();
                Mensaje = "Sala " + SalaParaAsignar.Nombre + " asignada a " + MonitorSeleccionado.Nombre + ".";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al asignar la sala: " + ex.Message);
            }
        }

        // Boton Quitar sala
        private void QuitarSala()
        {
            if (AsignacionSeleccionada == null)
            {
                return;
            }

            try
            {
                _repoAsignaciones.Delete(AsignacionSeleccionada);
                CargarSalasDelMonitor();
                Mensaje = "Sala quitada al monitor.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al quitar la sala: " + ex.Message);
            }
        }
    }
}
