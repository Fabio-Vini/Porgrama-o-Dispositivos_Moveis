// Trabalho Prático 03 - Rastreio Logístico
// Integrantes:
// Fábio Vinicius - Prontuário: CB3032116
// Kauã Felipe - Prontuário: CB3030725

using CommunityToolkit.Mvvm.ComponentModel;
using RastreioLogistico.Models;

namespace RastreioLogistico.ViewModels;

public partial class ResultadoViewModel : BaseViewModel
{
    [ObservableProperty]
    private Pacote? pacote;

    public void CarregarPacote(Pacote pacote)
    {
        Pacote = pacote;
    }
}
