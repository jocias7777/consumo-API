using ConsumoAPI.Models;
using ConsumoAPI.Services;

namespace ConsumoAPI;

public partial class MainPage : ContentPage
{
    private readonly ApiService _apiService = new ApiService();

    public MainPage()
    {
        InitializeComponent();
        CargarContactos();
    }

    private async void CargarContactos()
    {
        var contactos = await _apiService.ObtenerUsuariosAsync();
        ContactosCollection.ItemsSource = contactos;
        SubtitleLabel.Text = $"{contactos.Count} contactos encontrados";
    }

    private void OnActualizarClicked(object sender, EventArgs e)
    {
        CargarContactos();
    }
}