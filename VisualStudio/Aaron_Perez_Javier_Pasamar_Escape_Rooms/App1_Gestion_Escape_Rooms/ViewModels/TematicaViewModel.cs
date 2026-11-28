using App1_Gestion_Escape_Rooms.Data;
using App1_Gestion_Escape_Rooms.Models;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace App1_Gestion_Escape_Rooms.ViewModels
{
    public class TematicaViewModel : ViewModelBase
    {
        private GenericRepository<Tematica> _repo = null!;

        public ObservableCollection<Tematica> Tematicas { get; set; } = new ObservableCollection<Tematica>();

        private Tematica? _tematicaSeleccionada;
        public Tematica? TematicaSeleccionada
        {
            get => _tematicaSeleccionada;
            set
            {
                _tematicaSeleccionada = value;
                OnPropertyChanged(nameof(TematicaSeleccionada));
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

        public TematicaViewModel()
        {
            NuevoCommand = new RelayCommand(_ => NuevaTematica());
            GuardarCommand = new RelayCommand(_ => GuardarTematica(), _ => TematicaSeleccionada != null);
            EliminarCommand = new RelayCommand(_ => EliminarTematica(), _ => TematicaSeleccionada != null && TematicaSeleccionada.IdTematica != 0);
            CargarCommand = new RelayCommand(_ => CargarTematicas());

            CargarTematicas();
        }

        // Cargar los datos de la base de datos
        private void CargarTematicas()
        {
            try
            {
                _repo = new GenericRepository<Tematica>(new EscapeRoomsContext());
                Tematicas = _repo.GetAll();
                OnPropertyChanged(nameof(Tematicas));
                TematicaSeleccionada = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las temáticas: " + ex.Message);
            }
        }

        // Boton Nuevo: deja el formulario vacio
        private void NuevaTematica()
        {
            TematicaSeleccionada = new Tematica();
            Mensaje = "Rellena los datos de la nueva temática y pulsa Guardar.";
        }

        // Boton Guardar: inserta si es nuevo o modifica si ya existe
        private void GuardarTematica()
        {
            if (TematicaSeleccionada == null)
            {
                return;
            }

            TematicaSeleccionada.Nombre = (TematicaSeleccionada.Nombre ?? "").Trim();
            if (TematicaSeleccionada.Nombre == "")
            {
                MessageBox.Show("El nombre es obligatorio.");
                return;
            }

            // Comprobar que no se repite el nombre
            foreach (Tematica otra in Tematicas)
            {
                if (otra != TematicaSeleccionada && otra.Nombre.ToLower() == TematicaSeleccionada.Nombre.ToLower())
                {
                    MessageBox.Show("Ya existe una temática con ese nombre.");
                    return;
                }
            }

            try
            {
                if (TematicaSeleccionada.IdTematica == 0)
                {
                    _repo.Add(TematicaSeleccionada);
                    Mensaje = "Temática insertada correctamente.";
                }
                else
                {
                    _repo.Update(TematicaSeleccionada);
                    Mensaje = "Temática modificada correctamente.";
                }
                CargarTematicas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        // Boton Eliminar
        private void EliminarTematica()
        {
            if (TematicaSeleccionada == null)
            {
                return;
            }

            // Las salas no se borran, se quedan sin tematica (ON DELETE SET NULL)
            MessageBoxResult respuesta = MessageBox.Show(
                "Se eliminará la temática " + TematicaSeleccionada.Nombre + ". Las salas que la usan se quedarán sin temática. ¿Continuar?",
                "Eliminar temática", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (respuesta != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repo.Delete(TematicaSeleccionada);
                CargarTematicas();
                Mensaje = "Temática eliminada.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }
    }
}
