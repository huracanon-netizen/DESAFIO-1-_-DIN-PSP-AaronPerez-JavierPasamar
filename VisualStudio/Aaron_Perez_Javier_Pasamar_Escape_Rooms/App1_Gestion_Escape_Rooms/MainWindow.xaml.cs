using App1_Gestion_Escape_Rooms.Views;
using System.Windows;

namespace App1_Gestion_Escape_Rooms
{
    // Ventana principal, abre las demas ventanas
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Clientes_Click(object sender, RoutedEventArgs e)
        {
            ClienteView ventana = new ClienteView();
            ventana.Owner = this;
            ventana.Show();
        }

        private void Tematicas_Click(object sender, RoutedEventArgs e)
        {
            TematicaView ventana = new TematicaView();
            ventana.Owner = this;
            ventana.Show();
        }

        private void Salas_Click(object sender, RoutedEventArgs e)
        {
            SalaView ventana = new SalaView();
            ventana.Owner = this;
            ventana.Show();
        }

        private void Monitores_Click(object sender, RoutedEventArgs e)
        {
            MonitorView ventana = new MonitorView();
            ventana.Owner = this;
            ventana.Show();
        }

        private void Reservas_Click(object sender, RoutedEventArgs e)
        {
            ReservaView ventana = new ReservaView();
            ventana.Owner = this;
            ventana.Show();
        }

        private void Procesar_Click(object sender, RoutedEventArgs e)
        {
            ProcesarView ventana = new ProcesarView();
            ventana.Owner = this;
            ventana.Show();
        }

        private void Resultados_Click(object sender, RoutedEventArgs e)
        {
            ResultadoView ventana = new ResultadoView();
            ventana.Owner = this;
            ventana.Show();
        }

        private void AcercaDe_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Gestión Escape Rooms - Aplicación 1\n" +
                            "Versión 1.0\n" +
                            "Autores: Aarón Pérez Ruiz y Javier Pasamar\n" +
                            "2º DAM - Diseño de Interfaces y PSP",
                            "Acerca de", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Salir_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
