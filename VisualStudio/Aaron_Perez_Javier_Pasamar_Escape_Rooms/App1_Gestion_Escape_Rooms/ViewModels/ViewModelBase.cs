using System.ComponentModel;

namespace App1_Gestion_Escape_Rooms.ViewModels
{
    // Clase base de los ViewModels (INotifyPropertyChanged)
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        // Avisar a la vista de que ha cambiado una propiedad
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
