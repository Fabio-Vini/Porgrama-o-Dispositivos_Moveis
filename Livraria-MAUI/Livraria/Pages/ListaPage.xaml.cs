using Livraria.Data;
using Livraria.Models;

namespace Livraria.Pages;

public partial class ListaPage : ContentPage
{
    public ListaPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Carregar();
    }

    private async Task Carregar()
    {
        var livros = await LivroRepositorio.Instancia.Listar();
        Lista.ItemsSource = livros;
        Contagem.Text = livros.Count == 1 ? "1 livro" : $"{livros.Count} livros";
    }

    private async void Novo_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new FormularioPage(null));
    }

    private async void Lista_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Livro livro) return;

        Lista.SelectedItem = null;
        await Navigation.PushAsync(new FormularioPage(livro));
    }

    private async void Local_Clicked(object? sender, EventArgs e)
    {
        Local.Text = "Buscando localização...";

        try
        {
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (status != PermissionStatus.Granted)
            {
                Local.Text = "Permissão de localização negada.";
                return;
            }

            var pedido = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(15));
            var local = await Geolocation.Default.GetLocationAsync(pedido);

            if (local is null)
            {
                Local.Text = "Não foi possível obter a localização.";
                return;
            }

            Local.Text = $"Latitude: {local.Latitude:F6}\nLongitude: {local.Longitude:F6}";
        }
        catch (FeatureNotEnabledException)
        {
            Local.Text = "Ative o GPS do aparelho e tente novamente.";
        }
        catch (FeatureNotSupportedException)
        {
            Local.Text = "Este aparelho não oferece localização.";
        }
        catch (Exception)
        {
            Local.Text = "Erro ao consultar a localização.";
        }
    }
}
