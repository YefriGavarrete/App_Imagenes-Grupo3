using First_App_Imagenes.Data;
using First_App_Imagenes.Models;

namespace First_App_Imagenes.Views;

public partial class ListarPersonas : ContentPage
{
    private readonly PersonasDatabase personasDB = new();

    public ListarPersonas()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        ListaPersonas.ItemsSource = await personasDB.ObtenerPersonasAsync();
    }

    private async void ListaPersonas_Tapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item is Personas persona)
            await Navigation.PushAsync(new EditarPersona(persona));

        ListaPersonas.SelectedItem = null;
    }

    private async void Eliminar_Clicked(object sender, EventArgs e)
    {
        if (sender is not MenuItem menu || menu.CommandParameter is not Personas persona)
            return;

        bool confirmar = await DisplayAlert("Eliminar", $"¿Eliminar a {persona.Nombre}?", "Sí", "No");
        if (!confirmar)
            return;

        await personasDB.EliminarPersonaAsync(persona);
        ListaPersonas.ItemsSource = await personasDB.ObtenerPersonasAsync();
    }
}
