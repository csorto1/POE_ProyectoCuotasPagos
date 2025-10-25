using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ProyectoCuotasPagos.Helpers;
using ProyectoCuotasPagos.Data;

namespace ProyectoCuotasPagos.Views.Login
{
    /// <summary>
    /// Lógica de interacción para LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }
        private void Ingresar_Click(object sender, RoutedEventArgs e)
        {
            var correo = TxtCorreo.Text.Trim();
            var pass = TxtPassword.Password;
            LblErrorCorreo.Visibility = Visibility.Collapsed;
            LblErrorPassword.Visibility = Visibility.Collapsed;

            bool hayError = false;

            if (string.IsNullOrWhiteSpace(correo))
            {
                LblErrorCorreo.Visibility = Visibility.Visible;
                MessageBox.Show("El campo 'Correo' no puede ir vacío.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                hayError = true;
            }

            if (string.IsNullOrWhiteSpace(pass))
            {
                LblErrorPassword.Visibility = Visibility.Visible;
                MessageBox.Show("El campo 'Contraseña' no puede ir vacío.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                hayError = true;
            }

            if (hayError)
                return;
            using var db = new AppDbContext();
            var user = db.Usuarios.FirstOrDefault(u => u.Correo == correo);
            if (user != null && PasswordHelper.VerifyPassword(pass, user.PasswordHash, user.Salt))
            {
                MessageBox.Show($"Bienvenido {user.Nombre}\nRol: {user.Rol}", "Acceso permitido");

                var win = new UsuariosWindow(user.Rol);
                win.Show();

                Close();
            }
            else
            {
                MessageBox.Show("Credenciales inválidas", "Error",
               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}