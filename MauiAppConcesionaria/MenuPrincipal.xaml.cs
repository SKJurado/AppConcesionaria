namespace MauiAppConcesionaria;

public partial class MenuPrincipal : ContentPage
{
    public MenuPrincipal()
    {
        InitializeComponent();
    }

    // Abre el maestro de marcas (CRUD de marcas)
    private void cmdMarcas_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new Maestro());
    }

    // Abre la pagina para seleccionar marca y ver sus vehiculos
    private void cmdVehiculos_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new ModuloVehiculos());
    }
}