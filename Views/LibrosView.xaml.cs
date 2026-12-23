
using Biblioteca.Models;
using Biblioteca.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Biblioteca.Views;

public partial class LibrosView : UserControl
{
    private readonly LibroService _libroService = new();

    public LibrosView()
    {
        InitializeComponent();
    }
    private int _idLibroSeleccionado = 0;

    private async void LibrosView_Loaded(
        object sender, RoutedEventArgs e)
    {
        await CargarLibros();
        await CargarEditoriales();
        await CargarGeneros();
    }

    private async Task CargarLibros()
    {
        try
        {
            dgLibros.ItemsSource =
                await _libroService.ObtenerLibrosAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Error al cargar libros");
        }
    }

    private async void RegistrarLibro_Click(
        object sender, RoutedEventArgs e)
    {
        string nombre = txtNombre.Text.Trim();

        if (string.IsNullOrWhiteSpace(nombre))
        {
            MessageBox.Show("Introduce el nombre del libro.");
            return;
        }

        if (!int.TryParse(txtAnio.Text, out int anio))
        {
            MessageBox.Show("Introduce un año válido.");
            return;
        }

        if (cmbEditorial.SelectedValue == null ||
            cmbGenero.SelectedValue == null)
        {
            MessageBox.Show("Selecciona una editorial y un género.");
            return;
        }

        try
        {
            var libro = new Libro
            {
                NOMBRE_LIBRO = nombre,
                AÑO_PUBLICADO = anio,
                ID_EDITORIAL = (int)cmbEditorial.SelectedValue,
                ID_GENERO = (int)cmbGenero.SelectedValue
            };

            await _libroService.AgregarLibroAsync(libro);

            MessageBox.Show("Libro registrado correctamente.");

            LimpiarFormulario();
            await CargarLibros();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Error al registrar libro");
        }
    }

    private void LimpiarFormulario()
    {
        txtNombre.Clear();
        txtAnio.Clear();
        cmbEditorial.SelectedIndex = -1;
        cmbGenero.SelectedIndex = -1;

        _idLibroSeleccionado = 0;
        dgLibros.SelectedItem = null;
    }

    private void Limpiar_Click(object sender, RoutedEventArgs e)
    {
        LimpiarFormulario();
    }

    private async Task CargarEditoriales()
    {
        try
        {
            cmbEditorial.ItemsSource =
                await _libroService.ObtenerEditorialesAsync();

            cmbEditorial.SelectedIndex = -1;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Error al cargar editoriales");
        }
    }

    private async Task CargarGeneros()
    {
        try
        {
            cmbGenero.ItemsSource =
                await _libroService.ObtenerGenerosAsync();

            cmbGenero.SelectedIndex = -1;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Error al cargar géneros");
        }
    }   

    private void dgLibros_SelectionChanged(
    object sender, SelectionChangedEventArgs e)
{
    if (dgLibros.SelectedItem is Libro libro)
    {
        _idLibroSeleccionado = libro.ID;

        txtNombre.Text = libro.NOMBRE_LIBRO;
        txtAnio.Text = libro.AÑO_PUBLICADO.ToString();

        cmbEditorial.SelectedValue = libro.ID_EDITORIAL;
        cmbGenero.SelectedValue = libro.ID_GENERO;
    }
}

private async void ActualizarLibro_Click(
    object sender, RoutedEventArgs e)
{
    if (_idLibroSeleccionado == 0)
    {
        MessageBox.Show("Selecciona un libro de la tabla.");
        return;
    }

    string nombre = txtNombre.Text.Trim();

    if (string.IsNullOrWhiteSpace(nombre))
    {
        MessageBox.Show("Introduce el nombre del libro.");
        return;
    }

    if (!int.TryParse(txtAnio.Text, out int anio) ||
        anio < 1 || anio > DateTime.Now.Year)
    {
        MessageBox.Show("Introduce un año válido.");
        return;
    }

    if (cmbEditorial.SelectedValue == null ||
        cmbGenero.SelectedValue == null)
    {
        MessageBox.Show("Selecciona una editorial y un género.");
        return;
    }

    try
    {
        var libro = new Libro
        {
            ID = _idLibroSeleccionado,
            NOMBRE_LIBRO = nombre,
            AÑO_PUBLICADO = anio,
            ID_EDITORIAL = (int)cmbEditorial.SelectedValue,
            ID_GENERO = (int)cmbGenero.SelectedValue
        };

        await _libroService.ActualizarLibro(libro);

        MessageBox.Show("Libro actualizado correctamente.");

        LimpiarFormulario();
        _idLibroSeleccionado = 0;

        await CargarLibros();
    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.Message, "Error al actualizar");
    }
}

private async void EliminarLibro_Click(
    object sender, RoutedEventArgs e)
{
    if (_idLibroSeleccionado == 0)
    {
        MessageBox.Show("Selecciona un libro de la tabla.");
        return;
    }

    MessageBoxResult respuesta = MessageBox.Show(
        "¿Estás seguro de eliminar este libro?",
        "Confirmar eliminación",
        MessageBoxButton.YesNo,
        MessageBoxImage.Warning);

    if (respuesta != MessageBoxResult.Yes)
        return;

    try
    {
        await _libroService.EliminarLibroAsync(_idLibroSeleccionado);

        MessageBox.Show("Libro eliminado correctamente.");

        LimpiarFormulario();
        _idLibroSeleccionado = 0;

        await CargarLibros();
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            "No se pudo eliminar el libro. Puede tener ejemplares asociados.\n\n" + ex.Message,
            "Error al eliminar");
    }
}

}
