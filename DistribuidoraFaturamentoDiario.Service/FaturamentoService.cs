using DistribuidoraFaturamentoDiario.Domain.DTOs;
using DistribuidoraFaturamentoDiario.Domain.Interfaces;
using DistribuidoraFaturamentoDiario.Service.Interfaces;

namespace DistribuidoraFaturamentoDiario.Service;

public class FaturamentoService(IFaturamentoRepository faturamentoRepository) : IFaturamentoService
{
    private readonly IFaturamentoRepository _faturamentoRepository = faturamentoRepository;

    public EstatisticasFaturamentoDto ProcessarEstatisticas()
    {        
        var faturamentosValidos = _faturamentoRepository.ObterDados()
            .Where(faturamento => faturamento.Valor > 0)
            .ToList();

        if (faturamentosValidos.Count == 0)
            return new EstatisticasFaturamentoDto(0, 0, 0, 0);
        
        double menor = faturamentosValidos.Min(faturamento => faturamento.Valor);
        double maior = faturamentosValidos.Max(faturamento => faturamento.Valor);
        double media = faturamentosValidos.Average(faturamento => faturamento.Valor);
        
        int diasAcima = faturamentosValidos.Count(faturamento => faturamento.Valor > media);

        return new EstatisticasFaturamentoDto(menor, maior, diasAcima, media);
    }
}