namespace MauiAppConcesionaria;

public partial class MenuPrincipal : ContentPage
{
    public MenuPrincipal()
    {
        InitializeComponent();
    }

    private void cmdMarcas_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new MarcasPage());
    }

    private void cmdVehiculos_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new ModuloVehiculos());
    }
}