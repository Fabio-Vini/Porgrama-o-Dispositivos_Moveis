// Trabalho Prático 03 - Rastreio Logístico
// Integrantes:
// Fábio Vinicius - Prontuário: CB3032116
// Kauã Felipe - Prontuário: CB3030725

using RastreioLogistico.Models;

namespace RastreioLogistico.Services;

public class RastreamentoService
{
    private readonly List<Pacote> _pacotes = new()
    {
        new Pacote
        {
            Id = 1,
            CodigoRastreamento = "BR123456789",
            Status = "Em trânsito",
            DataEnvio = new DateTime(2026, 11, 1),
            PrevisaoEntrega = new DateTime(2026, 11, 6),
            LocalizacaoAtual = "São Paulo - SP",

            Historico = new List<EventoRastreamento>
            {
                new()
                {
                    Localizacao = "Santos - SP",
                    Descricao = "Objeto recebido na unidade de postagem",
                    DataHora = new DateTime(2026, 11, 1, 10, 30, 0)
                },
                new()
                {
                    Localizacao = "São Paulo - SP",
                    Descricao = "Objeto encaminhado para unidade de distribuição",
                    DataHora = new DateTime(2026, 11, 2, 14, 15, 0)
                }
            }
        },

        new Pacote
        {
            Id = 2,
            CodigoRastreamento = "BR987654321",
            Status = "Saiu para entrega",
            DataEnvio = new DateTime(2026, 10, 30),
            PrevisaoEntrega = new DateTime(2026, 11, 3),
            LocalizacaoAtual = "Cubatão - SP",

            Historico = new List<EventoRastreamento>
            {
                new()
                {
                    Localizacao = "Santos - SP",
                    Descricao = "Objeto recebido na unidade de postagem",
                    DataHora = new DateTime(2026, 10, 30, 9, 0, 0)
                },
                new()
                {
                    Localizacao = "Cubatão - SP",
                    Descricao = "Objeto saiu para entrega ao destinatário",
                    DataHora = new DateTime(2026, 11, 3, 8, 20, 0)
                }
            }
        }
    };

    public async Task<Pacote?> BuscarPacoteAsync(string codigo)
    {
        await Task.Delay(1000);

        return _pacotes.FirstOrDefault(p =>
            p.CodigoRastreamento.Equals(
                codigo.Trim(),
                StringComparison.OrdinalIgnoreCase
            )
        );
    }
}
