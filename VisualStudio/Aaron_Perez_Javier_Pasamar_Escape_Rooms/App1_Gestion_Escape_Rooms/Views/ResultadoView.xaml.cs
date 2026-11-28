using App1_Gestion_Escape_Rooms.ViewModels;
using System.Windows;

namespace App1_Gestion_Escape_Rooms.Views
{
    public partial class ResultadoView : Window
    {
        public ResultadoView()
        {
            InitializeComponent();
            // Enlazar la ventana con su ViewModel
            this.DataContext = new ResultadoViewModel();
        }
    }
}
