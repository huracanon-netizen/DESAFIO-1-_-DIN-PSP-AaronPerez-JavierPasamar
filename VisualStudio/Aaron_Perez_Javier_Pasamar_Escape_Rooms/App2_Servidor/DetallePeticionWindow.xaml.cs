using System.Windows;

namespace App2_Procesamiento
{
    // Ventana con el detalle de una peticion
    public partial class DetallePeticionWindow : Window
    {
        public DetallePeticionWindow(PeticionRegistro peticion)
        {
            InitializeComponent();
            // Enlazar los TextBox con la peticion
            DataContext = peticion;
        }

        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
