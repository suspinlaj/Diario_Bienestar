using DiarioBienestar.Modelos;
using DiarioBienestar.Repositorio;

namespace DiarioBienestar;

public partial class ListaRegistros : ContentPage
{
    private RegistrosRepository registrosRepository = new RegistrosRepository();

    public ListaRegistros()
	{
		InitializeComponent();
	}


    protected override void OnAppearing()
    {
        base.OnAppearing();
        collectionRegistros.ItemsSource = registrosRepository.CargarRegistros();
    }

    private async void OnEliminarRegistro(object sender, EventArgs e)
    {
        bool respuesta = await DisplayAlert("Eliminar", "¿Seguro que quieres borrar este día?", "Sí", "No");

        if (respuesta)
        {
            try
            {
                var button = (Button)sender;

                // 'BindingContext' del botón es el objeto de la fila específica.
                var registroEliminar = (RegistroDiario)button.BindingContext;

                registrosRepository.EliminarRegistro(registroEliminar);

                collectionRegistros.ItemsSource = null;
                collectionRegistros.ItemsSource = registrosRepository.CargarRegistros();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "No se pudo borrar: " + ex.Message, "Ok");
            }
        }
    }
}