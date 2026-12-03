using MauiAppConcesionaria.Data;
using MauiAppConcesionaria.Models;

namespace MauiAppConcesionaria
{
    // Pagina de DETALLE: CRUD de un vehiculo de la marca seleccionada
    public partial class MainPage : ContentPage
    {
        private Vehiculos vehiculos;
        private int marcaId;     // Id del maestro al que pertenece el vehiculo

        public MainPage(Vehiculo vehiculo, int marcaId)
        {
            InitializeComponent();
            vehiculos = new Vehiculos("concesionaria.db");
            this.marcaId = marcaId;

            Marca marca = new Marcas("concesionaria.db").LeerPorId(marcaId);
            MarcaLabel.Text = marca != null ? $"Marca: {marca.Nombre}" : "";
            MarcaIdEntry.Text = marcaId.ToString();

            if (vehiculo != null)
            {
                // modo edicion
                MostrarVehiculo(vehiculo);
            }
            else
            {
                // modo creacion
                LimpiarCampos();
            }
        }

        private void MostrarVehiculo(Vehiculo vehiculo)
        {
            IdEntry.Text = vehiculo.Id.ToString();
            ModeloEntry.Text = vehiculo.Modelo;
            AnioEntry.Text = vehiculo.Anio.ToString();
            ColorEntry.Text = vehiculo.Color;
            PrecioEntry.Text = vehiculo.Precio.ToString();
            KilometrajeEntry.Text = vehiculo.Kilometraje.ToString();
        }

        private void LimpiarCampos()
        {
            IdEntry.Text = string.Empty;
            ModeloEntry.Text = string.Empty;
            AnioEntry.Text = string.Empty;
            ColorEntry.Text = string.Empty;
            PrecioEntry.Text = string.Empty;
            KilometrajeEntry.Text = string.Empty;
        }

        private void cmdCrear_Clicked(object sender, EventArgs e)
        {
            try
            {
                var nuevoVehiculo = vehiculos.Insertar(
                    new Vehiculo
                    {
                        MarcaId = marcaId,
                        Modelo = ModeloEntry.Text,
                        Anio = Convert.ToInt32(AnioEntry.Text),
                        Color = ColorEntry.Text,
                        Precio = Convert.ToDouble(PrecioEntry.Text),
                        Kilometraje = Convert.ToDouble(KilometrajeEntry.Text)
                    }
                );
                IdEntry.Text = nuevoVehiculo.Id.ToString();
                DisplayAlertAsync("Éxito", "Vehículo creado con éxito", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al crear el vehículo. " + ex.Message, "OK");
            }
        }

        private void cmdLeer_Clicked(object sender, EventArgs e)
        {
            try
            {
                Vehiculo vehiculo = vehiculos.LeerPorId(Convert.ToInt32(IdEntry.Text));

                // Solo se muestran vehiculos de la marca actual
                if (vehiculo != null && vehiculo.MarcaId == marcaId)
                {
                    MostrarVehiculo(vehiculo);
                }
                else
                {
                    DisplayAlertAsync("Información", "Vehículo no encontrado en esta marca", "OK");
                }
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al leer el vehículo. " + ex.Message, "OK");
            }
        }

        private void cmdActualizar_Clicked(object sender, EventArgs e)
        {
            try
            {
                bool actualizado = vehiculos.Actualizar(new Vehiculo
                {
                    Id = Convert.ToInt32(IdEntry.Text),
                    MarcaId = marcaId,
                    Modelo = ModeloEntry.Text,
                    Anio = Convert.ToInt32(AnioEntry.Text),
                    Color = ColorEntry.Text,
                    Precio = Convert.ToDouble(PrecioEntry.Text),
                    Kilometraje = Convert.ToDouble(KilometrajeEntry.Text)
                });

                if (actualizado)
                    DisplayAlertAsync("Éxito", "Vehículo actualizado con éxito", "OK");
                else
                    DisplayAlertAsync("Información", "No se pudo actualizar el vehículo", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al actualizar el vehículo. " + ex.Message, "OK");
            }
        }

        private void cmdBorrar_Clicked(object sender, EventArgs e)
        {
            try
            {
                bool eliminado = vehiculos.Eliminar(Convert.ToInt32(IdEntry.Text));
                if (eliminado)
                {
                    LimpiarCampos();
                    DisplayAlertAsync("Éxito", "Vehículo eliminado con éxito", "OK");
                }
                else
                    DisplayAlertAsync("Información", "No se pudo eliminar el vehículo", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al borrar el vehículo. " + ex.Message, "OK");
            }
        }

        private void cmdVolver_Clicked(object sender, EventArgs e)
        {
            // regresar a la pagina maestro (alli se refresca la lista)
            Navigation.PopAsync();
        }
    }
}