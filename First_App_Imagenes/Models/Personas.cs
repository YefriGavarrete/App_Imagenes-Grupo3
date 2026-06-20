using SQLite;

namespace First_App_Imagenes.Models;

public class Personas
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; } = DateTime.Today;
    [Unique]
    public string Correo { get; set; } = string.Empty;
    [Unique]
    public string Telefono { get; set; } = string.Empty;
    public string FotoBase64 { get; set; } = string.Empty;

    [Ignore]
    public ImageSource? FotoImagen
    {
        get
        {
            if (string.IsNullOrWhiteSpace(FotoBase64))
                return null;

            try
            {
                byte[] bytes = Convert.FromBase64String(FotoBase64);
                return ImageSource.FromStream(() => new MemoryStream(bytes));
            }
            catch (FormatException)
            {
                return null;
            }
        }
    }
}
