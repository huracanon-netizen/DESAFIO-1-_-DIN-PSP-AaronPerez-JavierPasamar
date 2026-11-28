using App1_Gestion_Escape_Rooms.Data;
using App1_Gestion_Escape_Rooms.Models;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace App1_Gestion_Escape_Rooms.ViewModels
{
    public class ClienteViewModel : ViewModelBase
    {
        private GenericRepository<Cliente> _repo = null!;

        public ObservableCollection<Cliente> Clientes { get; set; } = new ObservableCollection<Cliente>();

        // Cliente seleccionado en la tabla
        private Cliente? _clienteSeleccionado;
        public Cliente? ClienteSeleccionado
        {
            get => _clienteSeleccionado;
            set
            {
                _clienteSeleccionado = value;
                OnPropertyChanged(nameof(ClienteSeleccionado));
            }
        }

        // Mensaje que sale abajo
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

        public ClienteViewModel()
        {
            NuevoCommand = new RelayCommand(_ => NuevoCliente());
            GuardarCommand = new RelayCommand(_ => GuardarCliente(), _ => ClienteSeleccionado != null);
            EliminarCommand = new RelayCommand(_ => EliminarCliente(), _ => ClienteSeleccionado != null && ClienteSeleccionado.IdCliente != 0);
            CargarCommand = new RelayCommand(_ => CargarClientes());

            CargarClientes();
        }

        // Cargar los datos de la base de datos
        private void CargarClientes()
        {
            try
            {
                // Contexto nuevo para que se pierdan los cambios sin guardar
                _repo = new GenericRepository<Cliente>(new EscapeRoomsContext());
                Clientes = _repo.GetAll();
                OnPropertyChanged(nameof(Clientes));
                ClienteSeleccionado = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los clientes: " + ex.Message);
            }
        }

        // Boton Nuevo: deja el formulario vacio
        private void NuevoCliente()
        {
            ClienteSeleccionado = new Cliente();
            Mensaje = "Rellena los datos del nuevo cliente y pulsa Guardar.";
        }

        // Boton Guardar: inserta si es nuevo o modifica si ya existe
        private void GuardarCliente()
        {
            if (ClienteSeleccionado == null)
            {
                return;
            }

            if (!ValidarCliente(ClienteSeleccionado))
            {
                return;
            }

            try
            {
                if (ClienteSeleccionado.IdCliente == 0)
                {
                    _repo.Add(ClienteSeleccionado);
                    Mensaje = "Cliente insertado correctamente.";
                }
                else
                {
                    _repo.Update(ClienteSeleccionado);
                    Mensaje = "Cliente modificado correctamente.";
                }
                CargarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        // Comprobar los datos antes de guardar
        private bool ValidarCliente(Cliente cliente)
        {
            // Quitar espacios y poner el DNI en mayusculas
            cliente.Dni = (cliente.Dni ?? "").Trim().ToUpper();
            cliente.Nombre = (cliente.Nombre ?? "").Trim();
            cliente.Email = (cliente.Email ?? "").Trim().ToLower();

            if (!DniCorrecto(cliente.Dni))
            {
                MessageBox.Show("El DNI debe tener 8 números y una letra (por ejemplo 12345678A).");
                return false;
            }
            if (cliente.Nombre == "")
            {
                MessageBox.Show("El nombre es obligatorio.");
                return false;
            }
            if (cliente.Email == "" || !cliente.Email.Contains("@") || !cliente.Email.Contains("."))
            {
                MessageBox.Show("El email no es correcto.");
                return false;
            }

            // El telefono no es obligatorio
            if (cliente.Telefono != null && cliente.Telefono.Trim() == "")
            {
                cliente.Telefono = null;
            }
            if (cliente.Telefono != null)
            {
                cliente.Telefono = cliente.Telefono.Trim();
                if (cliente.Telefono.Length != 9)
                {
                    MessageBox.Show("El teléfono debe tener 9 números.");
                    return false;
                }
                foreach (char c in cliente.Telefono)
                {
                    if (!char.IsDigit(c))
                    {
                        MessageBox.Show("El teléfono solo puede tener números.");
                        return false;
                    }
                }
            }

            // Comprobar que no se repite el DNI ni el email
            foreach (Cliente otro in Clientes)
            {
                if (otro != cliente && otro.Dni == cliente.Dni)
                {
                    MessageBox.Show("Ya existe un cliente con ese DNI.");
                    return false;
                }
                if (otro != cliente && otro.Email == cliente.Email)
                {
                    MessageBox.Show("Ya existe un cliente con ese email.");
                    return false;
                }
            }
            return true;
        }

        // Comprobar que el DNI tiene 8 numeros y una letra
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
        private void EliminarCliente()
        {
            if (ClienteSeleccionado == null)
            {
                return;
            }

            // Se borran tambien sus reservas (ON DELETE CASCADE)
            MessageBoxResult respuesta = MessageBox.Show(
                "Se eliminará el cliente " + ClienteSeleccionado.Nombre + " y también todas sus reservas y resultados. ¿Continuar?",
                "Eliminar cliente", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (respuesta != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repo.Delete(ClienteSeleccionado);
                CargarClientes();
                Mensaje = "Cliente eliminado.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }
    }
}
