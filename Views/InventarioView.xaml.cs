using System.Threading.Tasks;
using Biblioteca.Models;
using Biblioteca.Services;
using System;
using System.Windows;
using System.Windows.Controls;

namespace Biblioteca.Views;

public partial class InventarioView : UserControl
{
    private readonly InventarioService _servicio = new();

    public InventarioView()
    {
        InitializeComponent();
    }

    private async void InventarioView_Loaded(
        object sender, RoutedEventArgs e)
    {
        await CargarInventario();
    }

    private async Task CargarInventario()
    {
        try
        {
            dgInventario.ItemsSource =
                await _servicio.ObtenerInventarioAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Error al consultar inventario");
        }
    }

    private async void AgregarEjemplar_Click(
        object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(txtIdLibro.Text, out int idLibro))
        {
            MessageBox.Show("Introduce un ID de libro válido.");
            return;
        }

        string codigo = txtCodigo.Text.Trim();

        if (string.IsNullOrWhiteSpace(codigo))
        {
            MessageBox.Show("Introduce el código del ejemplar.");
            return;
        }

        try
        {
            await _servicio.AgregarEjemplarAsync(idLibro, codigo);

            MessageBox.Show("Ejemplar registrado correctamente.");

            txtIdLibro.Clear();
            txtCodigo.Clear();

            await CargarInventario();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Error al registrar ejemplar");
        }
    }

    private void QuitarTextoId(object sender, RoutedEventArgs e)
    {
        if (txtIdLibro.Text == "ID del libro")
            {
                txtIdLibro.Text = "";
                txtIdLibro.Foreground =
                    new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Colors.Black);
            }
    }
    

private void RestaurarTextoId(object sender, RoutedEventArgs e)
{
    if (string.IsNullOrWhiteSpace(txtIdLibro.Text))
    {
        txtIdLibro.Text = "ID del libro";
        txtIdLibro.Foreground =
            new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(148, 163, 184));
    }
}

private void QuitarTextoCodigo(object sender, RoutedEventArgs e)
{
    if (txtCodigo.Text == "Código del ejemplar")
    {
        txtCodigo.Text = "";
        txtCodigo.Foreground =
            new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Colors.Black);
    }
}

private void RestaurarTextoCodigo(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCodigo.Text))
        {
            txtCodigo.Text = "Código del ejemplar";
            txtCodigo.Foreground =
                new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(148, 163, 184));
        }
    }
}
