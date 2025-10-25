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

namespace ProyectoCuotasPagos.Views.Login
{
    /// <summary>
    /// Lógica de interacción para LogoutWindow.xaml
    /// </summary>
    public partial class LogoutWindow : Window
    {
        public LogoutWindow()
        {
            InitializeComponent();
        }

        private void ConfirmarLogout_Click(object sender, RoutedEventArgs e)
        {
            // Abrir la ventana de login
            var login = new LoginWindow();
            // Establecer como ventana principal
            Application.Current.MainWindow = login;
            login.Show();

            // Cerrar todas las demás ventanas (incluye la ventana que abrió este diálogo)
            foreach (Window w in Application.Current.Windows.Cast<Window>().ToList())
            {
                if (w != login)
                {
                    w.Close();
                }
            }
        }

        private void CancelarLogout_Click(object sender, RoutedEventArgs e)
        {
            this.Close(); // Cierra la ventana de confirmación
        }
    }
}