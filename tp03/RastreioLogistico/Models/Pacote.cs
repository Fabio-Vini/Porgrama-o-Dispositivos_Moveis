// Trabalho Prático 03 - Rastreio Logístico
// Integrantes:
// Fábio Vinicius - Prontuário: CB3032116
// Kauã Felipe - Prontuário: CB3030725

namespace RastreioLogistico.Models;

public class Pacote
{
    public int Id { get; set; }

    public string CodigoRastreamento { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime DataEnvio { get; set; }

    public DateTime PrevisaoEntrega { get; set; }

    public string LocalizacaoAtual { get; set; } = string.Empty;

    public List<EventoRastreamento> Historico { get; set; } = new();
}
