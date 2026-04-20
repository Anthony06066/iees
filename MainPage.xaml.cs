using System.Globalization;

namespace acedeño
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCalcularClicked(object sender, EventArgs e)
        {
            string nombre = NombreEntry.Text?.Trim() ?? string.Empty;
            string apellido = ApellidoEntry.Text?.Trim() ?? string.Empty;
            string edadText = EdadEntry.Text?.Trim() ?? string.Empty;
            string salarioText = SalarioEntry.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(apellido) || string.IsNullOrEmpty(edadText) || string.IsNullOrEmpty(salarioText))
            {
                await DisplayAlert("Error", "Por favor complete todos los campos.", "OK");
                return;
            }

            if (!int.TryParse(edadText, NumberStyles.Integer, CultureInfo.CurrentCulture, out int edad))
            {
                await DisplayAlert("Error", "La edad debe contener solo números.", "OK");
                return;
            }

            // Intentar parsear con la cultura actual y con invariant por si usan punto en vez de coma
            if (!decimal.TryParse(salarioText, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal salario) &&
                !decimal.TryParse(salarioText, NumberStyles.Number, CultureInfo.InvariantCulture, out salario))
            {
                await DisplayAlert("Error", "El salario debe contener solo números.", "OK");
                return;
            }

            decimal aporte = salario * 0.0945m;
            string aporteStr = aporte.ToString("N2", CultureInfo.CurrentCulture);

            string mensaje = $"Bienvenido \"{nombre} {apellido}\"\nTienes \"{edad}\" años\nTu aporte mensual es \"{aporteStr}\"";
            await DisplayAlert("Resultado", mensaje, "OK");
        }
    }
}
