using DiarioBienestar.Repositorio;
using DiarioBienestar.Modelos;

namespace DiarioBienestar;

public partial class Estadisticas : ContentPage
{
	private RegistrosRepository registrosRepository = new RegistrosRepository();
	public Estadisticas()
	{
		InitializeComponent();

        MostrarEstadisticasSemana();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        MostrarEstadisticasSemana();

    }

    private void MostrarEstadisticasSemana()
    {
        var registros = registrosRepository.CargarRegistros();

        // Usar los últimos 7 días
        var hoy = DateTime.Today;
        var hace7Dias = hoy.AddDays(-6);
        var registrosSemana = registros
            .Where(r => r.Fecha >= hace7Dias && r.Fecha <= hoy)
            .ToList();

        if (registrosSemana.Count == 0)
        {
            lblPromedioActividad.Text = "";
            imgPromedioEnergia.Source = "";
            progressActividad.Progress = 0;
            return;
        }

        // Calcular promedio actividad
        double promedioActividad = registrosSemana.Average(r => r.NivelActividad);
        // 0.## sirve para mostrar hasta dos decimales sin ceros innecesarios
        lblPromedioActividad.Text = promedioActividad.ToString("0.##");

        // Calcular promedio energía
        double promedioEnergia = registrosSemana.Average(r => r.NivelEnergia);

        // Mostrar la imagen redondeando
        int nivelEnergia = (int)Math.Round(promedioEnergia);
        imgPromedioEnergia.Source = $"carita{nivelEnergia}.png";

    
        // promedio general
        progressActividad.Progress = (promedioActividad + promedioEnergia) / 15.0;

        ColorFondo(promedioEnergia);
    }

    // Cambiar color del borde según el promedio de energía
    private void ColorFondo(double promedioEnergia)
    {
        if (promedioEnergia >= 4)
        {
            border.BackgroundColor = Color.FromArgb("#80bcdba7");
        }
        else if (promedioEnergia >= 2.5)
        {
            border.BackgroundColor = Color.FromArgb("#80ffa361");
        }
        else // Promedio menor a 2.5 (Mal)
        {
            border.BackgroundColor = Color.FromArgb("#80ea849c");
        }
    }
} 
    