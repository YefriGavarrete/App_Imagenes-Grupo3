using System.Net.Mail;
using First_App_Imagenes.Data;
using First_App_Imagenes.Models;

namespace First_App_Imagenes.Views;

public partial class PersonasPage : ContentPage
{
    private readonly PersonasDatabase personasDB = new();
    private string fotoBase64 = string.Empty;

    public PersonasPage()
    {
        InitializeComponent();
    }

    async Task<string?> TomarFotoBase64Async()
    {
        PermissionStatus permiso = await Permissions.RequestAsync<Permissions.Camera>();
        if (permiso != PermissionStatus.Granted)
        {
            await DisplayAlert("Permiso requerido", "Se necesita acceso a la cámara.", "OK");
            return null;
        }

        if (!MediaPicker.Default.IsCaptureSupported)
        {
            await DisplayAlert("Cámara", "No se puede capturar la foto.", "OK");
            return null;
        }

        FileResult? foto = await MediaPicker.Default.CapturePhotoAsync();
        if (foto is null)
            return null;

        using Stream stream = await foto.OpenReadAsync();
        using MemoryStream memoryStream = new();
        await stream.CopyToAsync(memoryStream);
        return Convert.ToBase64String(memoryStream.ToArray());
    }

    private async void btn_TomarFoto_Clicked(object sender, EventArgs e)
    {
        try
        {
            string? nuevaFoto = await TomarFotoBase64Async();
            if (nuevaFoto is null)
                return;

            fotoBase64 = nuevaFoto;
            FotoPreview.Source = ImageSource.FromStream(
                () => new MemoryStream(Convert.FromBase64String(fotoBase64)));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo tomar la fotografía: {ex.Message}", "OK");
        }
    }

    private async Task GuardarDatosAsync()
    {
        if (string.IsNullOrWhiteSpace(Nombre.Text) ||
            string.IsNullOrWhiteSpace(Apellido.Text) ||
            string.IsNullOrWhiteSpace(Correo.Text) ||
            string.IsNullOrWhiteSpace(Telefono.Text))
        {
            await DisplayAlert("Advertencia", "Debe completar todos los campos.", "OK");
            return;
        }

        string correo = Correo.Text.Trim();
        if (!MailAddress.TryCreate(correo, out _))
        {
            await DisplayAlert("Advertencia", "Ingrese un correo electrónico válido.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(fotoBase64))
        {
            await DisplayAlert("Advertencia", "Debe tomar una fotografía.", "OK");
            return;
        }

        Personas persona = new()
        {
            Nombre = Nombre.Text.Trim(),
            Apellido = Apellido.Text.Trim(),
            FechaNacimiento = FechaNacimiento.Date ?? DateTime.Today,
            Correo = correo,
            Telefono = Telefono.Text.Trim(),
            FotoBase64 = fotoBase64
        };

        try
        {
            await personasDB.GuardarPersonaAsync(persona);
            await DisplayAlert("Información", "Registro guardado.", "OK");
            LimpiarDatos();
            await Navigation.PushAsync(new ListarPersonas());
        }
        catch (SQLite.SQLiteException)
        {
            await DisplayAlert("Advertencia", "El correo o el teléfono ya están registrados.", "OK");
        }
    }

    private void LimpiarDatos()
    {
        Nombre.Text = string.Empty;
        Apellido.Text = string.Empty;
        FechaNacimiento.Date = DateTime.Today;
        Correo.Text = string.Empty;
        Telefono.Text = string.Empty;
        fotoBase64 = string.Empty;
        FotoPreview.Source = null;
        Nombre.Focus();
    }

    private async void btnguardar_clicked(object sender, EventArgs e)
    {
        await GuardarDatosAsync();
    }
        
    private void btnLimpiar_clicked(object sender, EventArgs e)
    {
        LimpiarDatos();
    }

    private async void btnListarPersonas_clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListarPersonas());

    }
       
}
