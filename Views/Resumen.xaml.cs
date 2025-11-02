using Taller3_Jgualotuna.Models;
using Taller3_Jgualotuna.Services;

namespace Taller3_Jgualotuna.Views
{
    public partial class Resumen : ContentPage
    {
        private Contacto contacto;
        private double aporteIESS;

        public Resumen(Contacto contacto)
        {
            InitializeComponent();
            this.contacto = contacto;
            Calcular();
        }

        private void Calcular()
        {
            aporteIESS = contacto.Salario * 0.0945;
            lblDatos.Text =
                $"Tipo Identificación: {contacto.TipoIdentificacion}\n" +
                $"Número: {contacto.Identificacion}\n" +
                $"Nombres: {contacto.Nombres} {contacto.Apellidos}\n" +
                $"Correo: {contacto.Correo}\n" +
                $"Salario: {contacto.Salario:C}\n" +
                $"Aporte IESS (9.45%): {aporteIESS:C}";
        }

        private async void OnExportarClicked(object sender, EventArgs e)
        {
            await ArchivoService.GuardarAsync(contacto, aporteIESS);
            await DisplayAlert("Éxito", "Datos exportados correctamente.", "OK");
        }
    }
}
