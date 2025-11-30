using DiarioBienestar.Repositorio;
using DiarioBienestar.Modelos;


namespace DiarioBienestar;

public partial class Registro : ContentPage
{

    private int contadorCarita = 5;
    private RegistrosRepository registrosRepository = new RegistrosRepository();

    public Registro()
	{
		InitializeComponent();

        activitySlider.ValueChanged += SliderActividadFisica_ValueChanged;
        progresoSemanal.Progress = activitySlider.Value / 10;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Limpiar();
    }

    private void Limpiar()
    {
        pickerFecha.Date = DateTime.Today;
        editorNota.Text = "";
        activitySlider.Value = 0;
        progresoSemanal.Progress = 0;
        contadorCarita = 5;
        imgCarita.Source = "carita5.png";
    }

    // GUARDAR REGISTRO AL DAR CLICK AL BOTÓN
    private void OnClickedGuardar(object sender, EventArgs e)
    {
        try
        {
            string colorFondo = ObtenerColorAleatorio();

            var nuevoRegistro = new RegistroDiario(
                pickerFecha.Date,
                editorNota.Text,
                (int)activitySlider.Value,
                contadorCarita,
                colorFondo
            );

            // comprobar si ya existe un registro para la misma fecha
            if (!registrosRepository.AgregarRegistro(nuevoRegistro))
            {
                DisplayAlert("Error", "Ya existe un registro para esta fecha", ":(");
                return;
            }

            DisplayAlert("Éxito", "Registro guardado con éxito", ":)");
            Limpiar();
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", "No se pudo guardar el registro", ":(");
        }
    }

    // Coger la Nota del editor
    private void editorNota_TextChanged(object sender, TextChangedEventArgs e)
    {
        Preferences.Set("notaDiaria", e.NewTextValue);
    }


    // Coger la fecha seleccionada en el Datepicker
    private void OnDateSelected(object sender, DateChangedEventArgs e)
    {
        var fechaSeleccionada = e.NewDate;
        Preferences.Set("fechaSeleccionada", fechaSeleccionada);
    }


    private void OnClickedBtnCarita(object sender, EventArgs e)
    {
        var boton = sender as Button;
        var txtBtn = boton.Text;

        if (txtBtn == "+")
        {
            if (contadorCarita < 5)
                contadorCarita++;
        }
        else
        {
            if (contadorCarita > 1)
                contadorCarita--;
        }

        imgCarita.Source = $"carita{contadorCarita}.png";

        // guardar el número de la carita
        Preferences.Set("nivelEnergia", contadorCarita);
    }
     
    private void SliderActividadFisica_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        // coger valor del slider
        double valorSlider = Convert.ToInt32(e.NewValue);
        Preferences.Set("nivelActividad", (int)valorSlider);

        // Actualiza el progreso en base al valor del slider
        progresoSemanal.Progress = e.NewValue / 10;
    }

    // obtener color random de fondo
    private string ObtenerColorAleatorio()
    {
        string[] listaColores = new string[]
        {
            "#80a4dff4", 
            "#80ffe392", 
            "#80ea849c",
            "#80bcdba7", 
            "#80ffa361",
            "#80bd8ee0"
        };

        Random random = new Random();
        int indice = random.Next(listaColores.Length);

        return listaColores[indice];
    }
}