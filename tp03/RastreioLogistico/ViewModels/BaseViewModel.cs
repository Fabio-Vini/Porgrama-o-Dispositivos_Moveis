// Trabalho Prático 03 - Rastreio Logístico
// Integrantes:
// Fábio Vinicius - Prontuário: CB3032116
// Kauã Felipe - Prontuário: CB3030725

using CommunityToolkit.Mvvm.ComponentModel;

namespace RastreioLogistico.ViewModels;

public partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    private bool estaCarregando;

    [ObservableProperty]
    private string mensagemErro = string.Empty;
}
