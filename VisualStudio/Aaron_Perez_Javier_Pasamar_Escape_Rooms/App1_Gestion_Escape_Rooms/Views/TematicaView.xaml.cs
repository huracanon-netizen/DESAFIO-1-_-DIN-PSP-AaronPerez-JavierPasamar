using App1_Gestion_Escape_Rooms.ViewModels;
using System.Windows;

namespace App1_Gestion_Escape_Rooms.Views
{
    public partial class TematicaView : Window
    {
        public TematicaView()
        {
            InitializeComponent();
            // Enlazar la ventana con su ViewModel
            this.DataContext = new TematicaViewModel();
        }
    }
}
