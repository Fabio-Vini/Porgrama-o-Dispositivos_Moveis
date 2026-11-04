// Trabalho Prático 03 - Rastreio Logístico
// Integrantes:
// Fábio Vinicius - Prontuário: CB3032116
// Kauã Felipe - Prontuário: CB3030725

using RastreioLogistico.Models;
using RastreioLogistico.ViewModels;

namespace RastreioLogistico.Views;

public partial class ResultadoPage : ContentPage
{
    private readonly ResultadoViewModel _viewModel;

    public ResultadoPage(ResultadoViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    public void CarregarPacote(Pacote pacote)
    {
        _viewModel.CarregarPacote(pacote);
    }
}
