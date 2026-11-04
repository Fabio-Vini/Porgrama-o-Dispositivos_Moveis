// Trabalho Prático 03 - Rastreio Logístico
// Integrantes:
// Fábio Vinicius - Prontuário: CB3032116
// Kauã Felipe - Prontuário: CB3030725

using Microsoft.Extensions.DependencyInjection;
using RastreioLogistico.Models;
using RastreioLogistico.ViewModels;

namespace RastreioLogistico.Views;

public partial class InicioPage : ContentPage
{
    public InicioPage(
        InicioViewModel viewModel,
        IServiceProvider services)
    {
        InitializeComponent();

        BindingContext = viewModel;

        viewModel.PacoteEncontrado += async (pacote) =>
        {
            var resultadoPage =
                services.GetRequiredService<ResultadoPage>();

            resultadoPage.CarregarPacote(pacote);

            await Navigation.PushAsync(resultadoPage);
        };
    }
}
