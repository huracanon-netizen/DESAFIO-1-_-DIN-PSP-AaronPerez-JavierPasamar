using App1_Gestion_Escape_Rooms.Data;
using App1_Gestion_Escape_Rooms.Models;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace App1_Gestion_Escape_Rooms.ViewModels
{
    public class SalaViewModel : ViewModelBase
    {
        private GenericRepository<Sala> _repoSalas = null!;
        private GenericRepository<Tematica> _repoTematicas = null!;

        public ObservableCollection<Sala> Salas { get; set; } = new ObservableCollection<Sala>();

        // Para el ComboBox de tematica
        public ObservableCollection<Tematica> Tematicas { get; set; } = new ObservableCollection<Tematica>();

        // Opciones de dificultad
        public List<string> Dificultades { get; set; } = new List<string> { "Facil", "Media", "Dificil" };

        private Sala? _salaSeleccionada;
        public Sala? SalaSeleccionada
        {
            get => _salaSeleccionada;
            set
            {
                _salaSeleccionada = value;
                OnPropertyChanged(nameof(SalaSeleccionada));

                // El precio va en texto y al guardar se pasa a decimal
                if (value != null)
                {
                    PrecioTexto = value.Precio.ToString();
                }
                else
                {
                    PrecioTexto = "";
                }
            }
        }

        private string _precioTexto = "";
        public string PrecioTexto
        {
            get => _precioTexto;
            set
            {
                _precioTexto = value;
                OnPropertyChanged(nameof(PrecioTexto));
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

        public SalaViewModel()
        {
            NuevoCommand = new RelayCommand(_ => NuevaSala());
            GuardarCommand = new RelayCommand(_ => GuardarSala(), _ => SalaSeleccionada != null);
            EliminarCommand = new RelayCommand(_ => EliminarSala(), _ => SalaSeleccionada != null && SalaSeleccionada.IdSala != 0);
            CargarCommand = new RelayCommand(_ => CargarSalas());

            CargarSalas();
        }

        // Cargar los datos de la base de datos
        private void CargarSalas()
        {
            try
            {
                // Mismo contexto para que salga el nombre de la tematica
                EscapeRoomsContext contexto = new EscapeRoomsContext();
                _repoSalas = new GenericRepository<Sala>(contexto);
                _repoTematicas = new GenericRepository<Tematica>(contexto);

                Tematicas = _repoTematicas.GetAll();
                Salas = _repoSalas.GetAll();
                OnPropertyChanged(nameof(Tematicas));
                OnPropertyChanged(nameof(Salas));
                SalaSeleccionada = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las salas: " + ex.Message);
            }
        }

        // Boton Nuevo: deja el formulario vacio
        private void NuevaSala()
        {
            SalaSeleccionada = new Sala
            {
                Dificultad = "Media",
                DuracionMaxMin = 60,
                MinJugadores = 2,
                MaxJugadores = 6
            };
            Mensaje = "Rellena los datos de la nueva sala y pulsa Guardar.";
        }

        // Boton Guardar: inserta si es nuevo o modifica si ya existe
        private void GuardarSala()
        {
            if (SalaSeleccionada == null)
            {
                return;
            }

            if (!ValidarSala(SalaSeleccionada))
            {
                return;
            }

            try
            {
                if (SalaSeleccionada.IdSala == 0)
                {
                    _repoSalas.Add(SalaSeleccionada);
                    Mensaje = "Sala insertada correctamente.";
                }
                else
                {
                    _repoSalas.Update(SalaSeleccionada);
                    Mensaje = "Sala modificada correctamente.";
                }
                CargarSalas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        // Comprobar los datos antes de guardar
        private bool ValidarSala(Sala sala)
        {
            sala.Nombre = (sala.Nombre ?? "").Trim();

            if (sala.Nombre == "")
            {
                MessageBox.Show("El nombre es obligatorio.");
                return false;
            }
            if (sala.Dificultad == null || sala.Dificultad == "")
            {
                MessageBox.Show("Elige una dificultad.");
                return false;
            }
            if (sala.DuracionMaxMin <= 0)
            {
                MessageBox.Show("La duración máxima tiene que ser mayor que 0.");
                return false;
            }
            if (sala.MinJugadores <= 0 || sala.MaxJugadores <= 0)
            {
                MessageBox.Show("El número de jugadores tiene que ser mayor que 0.");
                return false;
            }
            if (sala.MinJugadores > sala.MaxJugadores)
            {
                MessageBox.Show("El mínimo de jugadores no puede ser mayor que el máximo.");
                return false;
            }
            decimal precio;
            if (!decimal.TryParse(PrecioTexto, out precio))
            {
                MessageBox.Show("El precio tiene que ser un número (por ejemplo 15,50).");
                return false;
            }
            if (precio < 0)
            {
                MessageBox.Show("El precio no puede ser negativo.");
                return false;
            }
            sala.Precio = precio;

            // Comprobar que no se repite el nombre
            foreach (Sala otra in Salas)
            {
                if (otra != sala && otra.Nombre.ToLower() == sala.Nombre.ToLower())
                {
                    MessageBox.Show("Ya existe una sala con ese nombre.");
                    return false;
                }
            }
            return true;
        }

        // Boton Eliminar
        private void EliminarSala()
        {
            if (SalaSeleccionada == null)
            {
                return;
            }

            // Se borran tambien sus reservas y monitores asignados (ON DELETE CASCADE)
            MessageBoxResult respuesta = MessageBox.Show(
                "Se eliminará la sala " + SalaSeleccionada.Nombre + " junto con sus reservas, resultados y monitores asignados. ¿Continuar?",
                "Eliminar sala", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (respuesta != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repoSalas.Delete(SalaSeleccionada);
                CargarSalas();
                Mensaje = "Sala eliminada.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }
    }
}
