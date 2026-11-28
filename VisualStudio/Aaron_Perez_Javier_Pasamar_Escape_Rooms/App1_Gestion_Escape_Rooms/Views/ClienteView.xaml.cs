using App1_Gestion_Escape_Rooms.ViewModels;
using System.Windows;

namespace App1_Gestion_Escape_Rooms.Views
{
    public partial class ClienteView : Window
    {
        public ClienteView()
        {
            InitializeComponent();
            // Enlazar la ventana con su ViewModel
            this.DataContext = new ClienteViewModel();
        }
    }
}
