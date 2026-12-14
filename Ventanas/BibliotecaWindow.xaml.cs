using Microsoft.VisualBasic;
using Proyecto_final_UD2.Database;
using Proyecto_final_UD2.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Proyecto_final_UD2.Ventanas
{
    /// <summary>
    /// Lógica de interacción para BibliotecaWindow.xaml
    /// </summary>
    public partial class BibliotecaWindow : Window
    {
        public BibliotecaWindow()
        {
            InitializeComponent();

            Db.Inicializar();

            CrearListaPlataformas();
        }

        // Cargar plataformas en los dos controles.
        private void CrearListaPlataformas()
        {
            var plataformas = PlataformaDb.ObtenerTodos();

            lstPlataformas.ItemsSource = plataformas;
            cmbPlataformas.ItemsSource = plataformas;

            if (plataformas.Count > 0 && lstPlataformas.SelectedItem == null)
                lstPlataformas.SelectedIndex = 0;
        }

        // Cargar videojuegos de la plataforma seleccionada.
        private void CrearListaVideojuegos()
        {
            if (lstPlataformas.SelectedItem is Plataforma plataforma)
            {
                txtTituloListado.Text = "Juegos en " + plataforma.Nombre;

                var juegos = VideojuegoDb.ObtenerPorPlataforma(plataforma.Id);

                if (txtBuscar.Text.Length > 0)
                {
                    juegos = juegos.Where(j =>
                        j.Titulo.IndexOf(txtBuscar.Text,
                        StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                }

                lstVideojuegos.ItemsSource = juegos;
            }
            else
            {
                lstVideojuegos.ItemsSource = null;
            }
        }

        // Seleccionar plataforma.
        private void LstPlataformas_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            CrearListaVideojuegos();
            LimpiarCampos();
        }

        // Buscar videojuegos por título.
        private void TxtBuscar_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            if (lstPlataformas != null)
                CrearListaVideojuegos();
        }

        // Mostrar datos del videojuego seleccionado.
        private void LstVideojuegos_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (lstVideojuegos.SelectedItem is Videojuego videojuego)
            {
                txtTitulo.Text = videojuego.Titulo;
                txtNota.Text = videojuego.Nota.ToString();

                rbRpg.IsChecked = videojuego.Genero == "RPG";
                rbAccion.IsChecked = videojuego.Genero == "Acción";
                rbAventura.IsChecked = videojuego.Genero == "Aventura";

                chkCompletado.IsChecked = videojuego.Completado;

                cmbPlataformas.SelectedValue = videojuego.PlataformaId;

                txtEstado.Text = "Editando: " + videojuego.Titulo;
            }
        }

        // Guardar un videojuego nuevo o actualizar uno existente.
        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("El título no puede estar vacío");
                return;
            }

            if (!double.TryParse(txtNota.Text, out double nota)
                || nota < 0 || nota > 10)
            {
                MessageBox.Show("Introduce una nota entre 0 y 10");
                return;
            }

            if (cmbPlataformas.SelectedItem is not Plataforma plataforma)
            {
                MessageBox.Show("Selecciona una plataforma");
                return;
            }

            string genero = rbRpg.IsChecked == true ? "RPG" :
                rbAccion.IsChecked == true ? "Acción" : "Aventura";

            try
            {
                if (lstVideojuegos.SelectedItem is Videojuego videojuego)
                {
                    videojuego.Titulo = txtTitulo.Text;
                    videojuego.Genero = genero;
                    videojuego.Nota = nota;
                    videojuego.Completado = chkCompletado.IsChecked == true;
                    videojuego.PlataformaId = plataforma.Id;

                    VideojuegoDb.Actualizar(videojuego);

                    MessageBox.Show("Videojuego actualizado correctamente");
                }
                else
                {
                    Videojuego nuevo = new Videojuego
                    {
                        Titulo = txtTitulo.Text,
                        Genero = genero,
                        Nota = nota,
                        Completado = chkCompletado.IsChecked == true,
                        PlataformaId = plataforma.Id
                    };

                    VideojuegoDb.Insertar(nuevo);

                    MessageBox.Show("Videojuego añadido correctamente");
                }

                CrearListaVideojuegos();
                LimpiarCampos();
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Eliminar videojuego.
        private void BtnEliminarJuego_Click(object sender, RoutedEventArgs e)
        {
            if (lstVideojuegos.SelectedItem is Videojuego videojuego)
            {
                if (!ConfirmarEliminacion("juego", videojuego.Titulo))
                    return;

                VideojuegoDb.Eliminar(videojuego.Id);

                MessageBox.Show("Videojuego eliminado correctamente");

                CrearListaVideojuegos();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Selecciona un videojuego");
            }
        }

        // Limpiar formulario.
        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtTitulo.Clear();
            txtNota.Clear();

            rbRpg.IsChecked = true;
            rbAccion.IsChecked = false;
            rbAventura.IsChecked = false;

            chkCompletado.IsChecked = false;
            lstVideojuegos.SelectedItem = null;

            txtEstado.Text = "Nuevo videojuego";

            if (lstPlataformas.SelectedItem is Plataforma plataforma)
                cmbPlataformas.SelectedValue = plataforma.Id;
        }

        // Añadir plataforma.
        private void BtnAnadirPlataforma_Click(object sender, RoutedEventArgs e)
        {
            string nombre = Interaction.InputBox(
                "Nombre de la plataforma:", "Añadir plataforma");

            if (string.IsNullOrWhiteSpace(nombre))
                return;

            string fabricante = Interaction.InputBox(
                "Fabricante:", "Añadir plataforma");

            if (string.IsNullOrWhiteSpace(fabricante))
                return;

            Plataforma nueva = new Plataforma
            {
                Nombre = nombre.Trim(),
                Fabricante = fabricante.Trim()
            };

            PlataformaDb.Insertar(nueva);

            CrearListaPlataformas();

            MessageBox.Show("Plataforma añadida correctamente");
        }

        // Editar plataforma.
        private void BtnEditarPlataforma_Click(object sender, RoutedEventArgs e)
        {
            if (lstPlataformas.SelectedItem is Plataforma plataforma)
            {
                string nombre = Interaction.InputBox(
                    "Nombre:", "Editar plataforma", plataforma.Nombre);

                if (string.IsNullOrWhiteSpace(nombre))
                    return;

                string fabricante = Interaction.InputBox(
                    "Fabricante:", "Editar plataforma", plataforma.Fabricante);

                if (string.IsNullOrWhiteSpace(fabricante))
                    return;

                plataforma.Nombre = nombre.Trim();
                plataforma.Fabricante = fabricante.Trim();

                PlataformaDb.Actualizar(plataforma);

                CrearListaPlataformas();
                CrearListaVideojuegos();

                MessageBox.Show("Plataforma actualizada correctamente");
            }
            else
            {
                MessageBox.Show("Selecciona una plataforma");
            }
        }

        // Eliminar plataforma.
        private void BtnEliminarPlataforma_Click(object sender, RoutedEventArgs e)
        {
            if (lstPlataformas.SelectedItem is Plataforma plataforma)
            {
                if (!ConfirmarEliminacion("plataforma", plataforma.Nombre))
                    return;

                try
                {
                    PlataformaDb.Eliminar(plataforma.Id);

                    CrearListaPlataformas();
                    CrearListaVideojuegos();
                    LimpiarCampos();

                    MessageBox.Show("Plataforma eliminada correctamente");
                }
                catch
                {
                    MessageBox.Show(
                        "No puedes eliminar una plataforma que tiene videojuegos asociados");
                }
            }
            else
            {
                MessageBox.Show("Selecciona una plataforma");
            }
        }

        private bool ConfirmarEliminacion(string tipo, string nombre)
        {
            ConfirmacionEliminarWindow ventana =
                new ConfirmacionEliminarWindow(tipo, nombre)
                {
                    Owner = this
                };

            return ventana.ShowDialog() == true;
        }
    }
}
