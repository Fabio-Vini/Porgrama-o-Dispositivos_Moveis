// Trabalho Prático 03 - Rastreio Logístico
// Integrantes:
// Fábio Vinicius - Prontuário: CB3032116
// Kauã Felipe - Prontuário: CB3030725

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RastreioLogistico.Services;
using RastreioLogistico.Models;

namespace RastreioLogistico.ViewModels;

public partial class InicioViewModel : BaseViewModel
{
    private readonly RastreamentoService _rastreamentoService;

    [ObservableProperty]
    private string codigoRastreamento = string.Empty;

    public event Action<Pacote>? PacoteEncontrado;

    public InicioViewModel(RastreamentoService rastreamentoService)
    {
        _rastreamentoService = rastreamentoService;
    }

    [RelayCommand]
    private async Task ConsultarAsync()
    {
        if (string.IsNullOrWhiteSpace(CodigoRastreamento))
        {
            MensagemErro = "Digite um código de rastreamento.";
            return;
        }

        try
        {
            EstaCarregando = true;
            MensagemErro = string.Empty;

            var pacote = await _rastreamentoService
                .BuscarPacoteAsync(CodigoRastreamento);

            if (pacote == null)
            {
                MensagemErro = "Pacote não encontrado. Verifique o código.";
                return;
            }

            PacoteEncontrado?.Invoke(pacote);
        }
        catch (Exception)
        {
            MensagemErro = "Ocorreu um erro ao consultar o pacote.";
        }
        finally
        {
            EstaCarregando = false;
        }
    }
}
