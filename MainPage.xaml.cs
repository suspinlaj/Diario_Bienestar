
namespace DiarioBienestar
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            FrasesMotivadoras();
            Preferences.Clear(); // borrar nombre de las preferencias 

        }

        // Para que nada más iniciar la aplicación se pida el nombre
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            

            // tiempo de espera para que salga el display
            await Task.Delay(500);


            // comprobar si ya existe un nombre guardado
            if (!Preferences.ContainsKey("NombreUsuario"))
            {
                await PedirNombre();

            }
            // coger el nombre del usuario guardado en preferencias
            string nombreUsuario = Preferences.Get("NombreUsuario", "");
            NombreUsuario.Text = nombreUsuario;
            

        }

        // metodo para pedir el nombre
        private async Task PedirNombre()
        {
            // pedir nombre usuario
            string nombre = await DisplayPromptAsync("Bienvenido", "Introduce tu nombre:");


            if (!string.IsNullOrWhiteSpace(nombre))
            {
                if(nombre.Length <= 10)
                {
                    Preferences.Set("NombreUsuario", nombre.ToLower());
                }
                else
                {
                    await DisplayAlert("Error", "El nombre es demasiado largo", "Reintentar");

                    // para obligar a que inserte un nombre 
                    await PedirNombre();
                }
                
            }
            else
            {
                await DisplayAlert("Error", "Debes introducir un nombre", "Reintentar");

                // para obligar a que inserte un nombre 
                await PedirNombre();
            }
        }

        public void FrasesMotivadoras()
        {
            List<String> frases = new List<string> { "Sigue adelante", "Haz que suceda", "Cree en ti", "Hoy es el día", "Nunca te rindas", "Vive sin límites", "Simplemente hazlo", "Sé el cambio", "Tú puedes con todo" };

            var random = new Random();

            string FraseMotivadoraAleatoria = frases[random.Next(frases.Count)];
            FraseMotivadora.Text = FraseMotivadoraAleatoria;
        }
    }
}