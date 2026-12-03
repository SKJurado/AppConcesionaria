using MauiAppConcesionaria.Data;
using MauiAppConcesionaria.Models;

namespace MauiAppConcesionaria;

public partial class Maestro : ContentPage
{
    Marcas marcas;

    public Maestro()
    {
        InitializeComponent();
        marcas = new Marcas("concesionaria.db");
        new Vehiculos("concesionaria.db");
    }

    private void CargarMarcas()
    {
        MarcasCollectionView.ItemsSource = marcas.Leer();
    }

    private void LimpiarCampos()
    {
        IdEntry.Text = string.Empty;
        NombreEntry.Text = string.Empty;
        PaisOrigenEntry.Text = string.Empty;
    }

    private void cmdLeer_Clicked(object sender, EventArgs e)
    {
        try
        {
            Marca marca = marcas.LeerPorId(Convert.ToInt32(IdEntry.Text));
            if (marca != null)
            {
                NombreEntry.Text = marca.Nombre;
                PaisOrigenEntry.Text = marca.PaisOrigen;
            }
            else
            {
                LimpiarCampos();
                DisplayAlertAsync("Información", "Marca no encontrada", "Ok");
            }
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", "Error al leer la marca. " + ex.Message, "Ok");
        }
    }

    private void cmdCrear_Clicked(object sender, EventArgs e)
    {
        try
        {
            var nuevaMarca = marcas.Insertar(new Marca
            {
                Nombre = NombreEntry.Text,
                PaisOrigen = PaisOrigenEntry.Text
            });
            IdEntry.Text = nuevaMarca.Id.ToString();
            CargarMarcas();
            DisplayAlertAsync("Éxito", "Marca creada con éxito", "Ok");
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", "Error al crear la marca. " + ex.Message, "Ok");
        }
    }

    private void cmdActualizar_Clicked(object sender, EventArgs e)
    {
        try
        {
            bool actualizado = marcas.Actualizar(new Marca
            {
                Id = Convert.ToInt32(IdEntry.Text),
                Nombre = NombreEntry.Text,
                PaisOrigen = PaisOrigenEntry.Text
            });

            if (actualizado)
            {
                CargarMarcas();
                DisplayAlertAsync("Éxito", "Marca actualizada con éxito", "Ok");
            }
            else
                DisplayAlertAsync("Información", "No se pudo actualizar la marca", "Ok");
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", "Error al actualizar la marca. " + ex.Message, "Ok");
        }
    }

    private async void cmdBorrar_Clicked(object sender, EventArgs e)
    {
        try
        {
            int id = Convert.ToInt32(IdEntry.Text);

            bool confirmar = await DisplayAlertAsync("Confirmar",
                "Se borrará la marca y TODOS sus vehículos. ¿Desea continuar?", "Sí", "No");
            if (!confirmar) return;

            if (marcas.Eliminar(id))
            {
                LimpiarCampos();
                CargarMarcas();
                await DisplayAlertAsync("Éxito", "Marca eliminada con éxito", "Ok");
            }
            else
                await DisplayAlertAsync("Información", "No se pudo eliminar la marca", "Ok");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al borrar la marca. " + ex.Message, "Ok");
        }
    }

    // Lista todas las marcas en la parte de abajo
    private void cmdVerMarcas_Clicked(object sender, EventArgs e)
    {
        try
        {
            CargarMarcas();
            if (marcas.Leer().Count == 0)
            {
                DisplayAlertAsync("Información", "No hay marcas registradas", "Ok");
            }
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", "Error al listar las marcas. " + ex.Message, "Ok");
        }
    }

    // Al tocar una marca de la lista se cargan sus datos en los campos
    private void MarcasCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Marca marcaSeleccionada = (Marca)e.CurrentSelection.FirstOrDefault();
        if (marcaSeleccionada == null) return;

        IdEntry.Text = marcaSeleccionada.Id.ToString();
        NombreEntry.Text = marcaSeleccionada.Nombre;
        PaisOrigenEntry.Text = marcaSeleccionada.PaisOrigen;

        MarcasCollectionView.SelectedItem = null;
    }

    private void cmdVolver_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}