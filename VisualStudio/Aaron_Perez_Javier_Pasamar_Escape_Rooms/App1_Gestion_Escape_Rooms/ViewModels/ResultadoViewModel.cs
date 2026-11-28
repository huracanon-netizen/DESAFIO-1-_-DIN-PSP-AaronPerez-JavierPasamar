using App1_Gestion_Escape_Rooms.Data;
using App1_Gestion_Escape_Rooms.Models;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace App1_Gestion_Escape_Rooms.ViewModels
{
    // Resultados que nos ha devuelto la App 2
    public class ResultadoViewModel : ViewModelBase
    {
        private GenericRepository<Resultado> _repo = null!;

        public ObservableCollection<Resultado> Resultados { get; set; } = new ObservableCollection<Resultado>();

        private Resultado? _resultadoSeleccionado;
        public Resultado? ResultadoSeleccionado
        {
            get => _resultadoSeleccionado;
            set
            {
                _resultadoSeleccionado = value;
                OnPropertyChanged(nameof(ResultadoSeleccionado));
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

        public ICommand CargarCommand { get; }
        public ICommand EliminarCommand { get; }

        public ResultadoViewModel()
        {
            CargarCommand = new RelayCommand(_ => CargarResultados());
            EliminarCommand = new RelayCommand(_ => EliminarResultado(), _ => ResultadoSeleccionado != null);

            CargarResultados();
        }

        // Cargar los datos de la base de datos
        private void CargarResultados()
        {
            try
            {
                EscapeRoomsContext contexto = new EscapeRoomsContext();
                _repo = new GenericRepository<Resultado>(contexto);

                // Cargar reservas, salas y clientes para que salgan los nombres
                contexto.Clientes.ToList();
                contexto.Salas.ToList();
                contexto.Reservas.ToList();
                Resultados = _repo.GetAll();
                OnPropertyChanged(nameof(Resultados));
                Mensaje = "Hay " + Resultados.Count + " resultados guardados.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los resultados: " + ex.Message);
            }
        }

        // Boton Eliminar
        private void EliminarResultado()
        {
            if (ResultadoSeleccionado == null)
            {
                return;
            }

            MessageBoxResult respuesta = MessageBox.Show(
                "¿Eliminar el resultado " + ResultadoSeleccionado.IdSolicitud + "?",
                "Eliminar resultado", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (respuesta != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repo.Delete(ResultadoSeleccionado);
                CargarResultados();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }
    }
}
