using Taller3_Jgualotuna.Models;

namespace Taller3_Jgualotuna.Views
{
    public partial class Ingreso : ContentPage
    {
        public Ingreso()
        {
            InitializeComponent();
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            if (pkIdentificacion.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtIdentificacion.Text) ||
                string.IsNullOrWhiteSpace(txtNombres.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                string.IsNullOrWhiteSpace(txtSalario.Text))
            {
                await DisplayAlert("Error", "Todos los campos son obligatorios.", "OK");
                return;
            }

            if (pkIdentificacion.SelectedItem.ToString() == "CI" && txtIdentificacion.Text.Length != 10)
            {
                await DisplayAlert("Error", "La cédula debe tener 10 dígitos.", "OK");
                return;
            }

            if (pkIdentificacion.SelectedItem.ToString() == "RUC" && txtIdentificacion.Text.Length != 13)
            {
                await DisplayAlert("Error", "El RUC debe tener 13 dígitos.", "OK");
                return;
            }

            var contacto = new Contacto
            {
                TipoIdentificacion = pkIdentificacion.SelectedItem.ToString(),
                Identificacion = txtIdentificacion.Text,
                Nombres = txtNombres.Text,
                Apellidos = txtApellidos.Text,
                FechaNacimiento = dpFecha.Date,
                Correo = txtCorreo.Text,
                Salario = double.Parse(txtSalario.Text)
            };

            await Navigation.PushAsync(new Resumen(contacto));
        }
    }
}
