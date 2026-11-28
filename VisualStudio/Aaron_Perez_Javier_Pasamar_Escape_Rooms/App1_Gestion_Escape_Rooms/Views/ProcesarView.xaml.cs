using App1_Gestion_Escape_Rooms.ViewModels;
using System.Windows;

namespace App1_Gestion_Escape_Rooms.Views
{
    public partial class ProcesarView : Window
    {
        public ProcesarView()
        {
            InitializeComponent();
            // Enlazar la ventana con su ViewModel
            this.DataContext = new ProcesarViewModel();
        }
    }
}
