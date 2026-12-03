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

    // Cada vez que se muestra la pagina se recargan marcas y vehiculos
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
                // Espera a que el usuario pulse Ok
                await DisplayAlertAsync("Información",
                    "No hay marcas registradas. Primero cree una en el Módulo de Marcas", "Ok");

                // Regresa al menú
                await Navigation.PopAsync();
                return;
            }

            // Mantener seleccionada la marca que estaba elegida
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

    // Al elegir una marca en el Picker se listan sus vehiculos
    private void MarcaPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (MarcaPicker.SelectedItem is Marca marca)
        {
            marcaSeleccionadaId = marca.Id;
            InfoLabel.Text = $"Vehículos de {marca.Nombre} (toque uno para editarlo)";
            CargarVehiculos();
        }
    }

    // MAESTRO -> DETALLE: editar vehiculo
    private void VehiculosCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Vehiculo vehiculoSeleccionado = (Vehiculo)e.CurrentSelection.FirstOrDefault();
        if (vehiculoSeleccionado == null) return;

        VehiculosCollectionView.SelectedItem = null;
        Navigation.PushAsync(new MainPage(vehiculoSeleccionado, marcaSeleccionadaId));
    }

    // Nuevo vehiculo para la marca elegida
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