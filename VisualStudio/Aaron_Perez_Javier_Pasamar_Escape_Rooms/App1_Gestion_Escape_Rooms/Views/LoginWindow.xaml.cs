using System.Windows;

namespace App1_Gestion_Escape_Rooms.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        // El PasswordBox no se puede enlazar con Binding, se lee con .Password
        private void Entrar_Click(object sender, RoutedEventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Password;

            if (usuario == "" || password == "")
            {
                txtError.Text = "Escribe el usuario y la contraseña.";
                return;
            }

            // Usuario y contraseña de la aplicacion
            if (usuario == "admin" && password == "1234")
            {
                MainWindow ventana = new MainWindow();
                ventana.Show();
                Close();
            }
            else
            {
                txtError.Text = "Usuario o contraseña incorrectos.";
                txtPassword.Clear();
            }
        }
    }
}
