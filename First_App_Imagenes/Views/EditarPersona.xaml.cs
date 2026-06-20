using System.Net.Mail;
using First_App_Imagenes.Data;
using First_App_Imagenes.Models;

namespace First_App_Imagenes.Views;

public partial class EditarPersona : ContentPage
{
    private readonly Personas persona;
    private readonly PersonasDatabase personasDB = new();

    public EditarPersona(Personas personaSeleccionada)
    {
        InitializeComponent();
        persona = personaSeleccionada;

        Nombre.Text = persona.Nombre;
        Apellido.Text = persona.Apellido;
        FechaNacimiento.Date = persona.FechaNacimiento;
        Correo.Text = persona.Correo;
        Telefono.Text = persona.Telefono;
        FotoPreview.Source = persona.FotoImagen;
    }

    private async Task CambiarFotoAsync()
    {
        try
        {
            PermissionStatus permiso = await Permissions.RequestAsync<Permissions.Camera>();
            if (permiso != PermissionStatus.Granted)
            {
                await DisplayAlert("Permiso requerido", "Se necesita acceso a la camara.", "OK");
                return;
            }

            FileResult? foto = await MediaPicker.Default.CapturePhotoAsync();
            if (foto is null)
                return;

            using Stream stream = await foto.OpenReadAsync();
            using MemoryStream memoryStream = new();
            await stream.CopyToAsync(memoryStream);

            persona.FotoBase64 = Convert.ToBase64String(memoryStream.ToArray());
            FotoPreview.Source = persona.FotoImagen;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo tomar la foto: {ex.Message}", "OK");
        }
    }

    private async Task ActualizarAsync()
    {
        if (string.IsNullOrWhiteSpace(Nombre.Text) ||
            string.IsNullOrWhiteSpace(Apellido.Text) ||
            string.IsNullOrWhiteSpace(Correo.Text) ||
            string.IsNullOrWhiteSpace(Telefono.Text))
        {
            await DisplayAlert("Advertencia", "Debe completar todos los campos.", "O    K");
            return;
        }

        if (!MailAddress.TryCreate(Correo.Text.Trim(), out _))
        {
            await DisplayAlert("Advertencia", "Ingrese un correo electrónico válido.", "OK");
            return;
        }

        persona.Nombre = Nombre.Text.Trim();
        persona.Apellido = Apellido.Text.Trim();
        persona.FechaNacimiento = FechaNacimiento.Date ?? DateTime.Today;
        persona.Correo = Correo.Text.Trim();
        persona.Telefono = Telefono.Text.Trim();

        try
        {
            await personasDB.GuardarPersonaAsync(persona);
            await DisplayAlert("Información", "Registro actualizado.", "OK");
            await Navigation.PopAsync();
        }
        catch (SQLite.SQLiteException)
        {
            await DisplayAlert("Advertencia", "El correo o el teléfono ya están registrados.", "OK");
        }
    }

    private async void btnCambiarFoto_Clicked(object? sender, EventArgs e)
    {
        await CambiarFotoAsync();
    }

    private async void btnActualizar_Clicked(object? sender, EventArgs e)
    {
        await ActualizarAsync();
    }
}
