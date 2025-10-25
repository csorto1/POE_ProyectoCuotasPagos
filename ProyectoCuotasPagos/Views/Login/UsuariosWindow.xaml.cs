using ProyectoCuotasPagos.Data;
using ProyectoCuotasPagos.Models;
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
    /// Lógica de interacción para UsuariosWindow.xaml
    /// </summary>
    public partial class UsuariosWindow : Window
    {
        private readonly string rolUsuario;
        public UsuariosWindow(string rol)
        {
            InitializeComponent();
            rolUsuario = rol;
            Cargar();
            ConfigurarPermisos();
        }

        private void ConfigurarPermisos()
        {
            if (!string.Equals(rolUsuario, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                AgregarBtn.IsEnabled = false;
                EditarBtn.IsEnabled = false;
                EliminarBtn.IsEnabled = false;
            }
        }

        private void Cargar()
        {
            using var db = new AppDbContext();
            GridUsuarios.ItemsSource = db.Usuarios.OrderBy(u => u.Id).ToList();
        }
        private void Refrescar_Click(object sender, RoutedEventArgs e) => Cargar();
        private void Agregar_Click(object sender, RoutedEventArgs e)
        {
            var modal = new UsuarioModal();
            if (modal.ShowDialog() == true)
            {
                using var db = new AppDbContext();
                db.Usuarios.Add(modal.Usuario);
                db.SaveChanges();
                Cargar();
            }
            MessageBox.Show("Agregado correctamente.", "Éxito",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void Editar_Click(object sender, RoutedEventArgs e)
        {
            if (GridUsuarios.SelectedItem is not Usuario sel)
            {
                MessageBox.Show("Seleccione un usuario.");
                return;
            }
            using var db = new AppDbContext();
            var usuario = db.Usuarios.FirstOrDefault(x => x.Id == sel.Id);
            if (usuario == null) return;
            var modal = new UsuarioModal(usuario);
            if (modal.ShowDialog() == true)
            {
                db.Update(usuario);
                db.SaveChanges();
                Cargar();
            }
            MessageBox.Show("Editado realizado correctamente.", "Éxito",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            if (GridUsuarios.SelectedItem is not Usuario sel)
            {
                MessageBox.Show("Seleccione un usuario.");
                return;
            }
            var confirmar = MessageBox.Show($"¿Eliminar a '{sel.Nombre}'?",
           "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirmar != MessageBoxResult.Yes) return;
            using var db = new AppDbContext();
            db.Usuarios.Remove(sel);
            db.SaveChanges();
            Cargar();
            MessageBox.Show("Usuario eliminado correctamente.", "Éxito",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            // Abrir la ventana de confirmación de logout
            LogoutWindow logoutWindow = new LogoutWindow();
            logoutWindow.ShowDialog();
        }
    }
}
