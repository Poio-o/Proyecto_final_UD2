using System.Windows;

namespace Proyecto_final_UD2.Ventanas
{
    public partial class ConfirmacionEliminarWindow : Window
    {
        public ConfirmacionEliminarWindow(string tipo, string nombre)
        {
            InitializeComponent();

            txtTitulo.Text = $"¿Eliminar este {tipo}?";
            txtDescripcion.Text = $"Se eliminará «{nombre}» de tu biblioteca.";
        }

        private void Cancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}
