using MauiAppConcesionaria.Data;
using MauiAppConcesionaria.Models;

namespace MauiAppConcesionaria;

public partial class ModuloVehiculos : ContentPage
{
    Marcas marcas;
    Vehiculos vehiculos;
    int marcaSeleccionadaId = 0;

    public ModuloVehiculos()
    {
        InitializeComponent();
        marcas = new Marcas("concesionaria.db");
        vehiculos = new Vehiculos("concesionaria.db");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarMarcas();
    }

    private async void CargarMarcas()
    {
        try
        {
            List<Marca> lista = marcas.Leer();
            MarcaPicker.ItemsSource = lista;

            if (lista.Count == 0)
            {
                await DisplayAlertAsync("Información",
                    "No hay marcas registradas. Primero cree una en el Módulo de Marcas", "Ok");

                await Navigation.PopAsync();
                return;
            }

            if (marcaSeleccionadaId > 0)
            {
                Marca marca = lista.FirstOrDefault(m => m.Id == marcaSeleccionadaId);
                if (marca != null)
                    MarcaPicker.SelectedItem = marca;
                else
                    marcaSeleccionadaId = 0;
            }

            CargarVehiculos();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al cargar las marcas. " + ex.Message, "Ok");
        }
    }       

    private void CargarVehiculos()
    {
        if (marcaSeleccionadaId == 0)
        {
            VehiculosCollectionView.ItemsSource = null;
            return;
        }
        VehiculosCollectionView.ItemsSource = vehiculos.LeerPorMarca(marcaSeleccionadaId);
    }

    private void MarcaPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (MarcaPicker.SelectedItem is Marca marca)
        {
            marcaSeleccionadaId = marca.Id;
            InfoLabel.Text = $"Vehículos de {marca.Nombre} (toque uno para editarlo)";
            CargarVehiculos();
        }
    }

    private void VehiculosCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Vehiculo vehiculoSeleccionado = (Vehiculo)e.CurrentSelection.FirstOrDefault();
        if (vehiculoSeleccionado == null) return;

        VehiculosCollectionView.SelectedItem = null;
        Navigation.PushAsync(new MainPage(vehiculoSeleccionado, marcaSeleccionadaId));
    }

    private void cmdNuevoVehiculo_Clicked(object sender, EventArgs e)
    {
        if (marcaSeleccionadaId == 0)
        {
            DisplayAlertAsync("Información", "Primero seleccione una marca", "Ok");
            return;
        }
        Navigation.PushAsync(new MainPage(null, marcaSeleccionadaId));
    }
    private void cmdVolver_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}