using ProyectoCuotasPagos.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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
    /// Lógica de interacción para UsuarioModal.xaml
    /// </summary>
    public partial class UsuarioModal : Window
    {
        public Usuario Usuario { get; private set; }
        private bool esEdition;
        public UsuarioModal(Usuario usuario = null)
        {
            InitializeComponent();
            if (usuario != null)
            {
                Usuario = usuario;
                TxtNombre.Text = usuario.Nombre;
                TxtCorreo.Text = usuario.Correo;
                esEdition = true;
            }
            else
            {
                Usuario = new Usuario();
                esEdition = false;
            }
        }
        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio", "Validación",
                MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtCorreo.Text))
            {
                MessageBox.Show("El correo es obligatorio", "Validación",
                MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtCorreo.Focus();
                return;
            }

            if (!esEdition && string.IsNullOrWhiteSpace(TxtPassword.Password))
            {
                MessageBox.Show("La contraseña es obligatoria para un nuevo usuario",
                "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtPassword.Focus();
                return;
            }

            Usuario.Nombre = TxtNombre.Text.Trim();
            Usuario.Correo = TxtCorreo.Text.Trim();
            Usuario.Rol = TxtRol.Text.Trim();

            if (!string.IsNullOrWhiteSpace(TxtPassword.Password))
            {
                var saltBytes = new byte[16];
                using (var rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(saltBytes);
                }
                var salt = Convert.ToBase64String(saltBytes);

                Usuario.PasswordHash = Helpers.PasswordHelper.HashPassword(TxtPassword.Password, salt);
                Usuario.Salt = salt;
            }

            MessageBox.Show("Mantenimiento realizado correctamente.", "Éxito",
                MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }

        private void Cancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}