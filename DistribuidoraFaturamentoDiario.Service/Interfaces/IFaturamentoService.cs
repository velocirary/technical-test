using DistribuidoraFaturamentoDiario.Domain.DTOs;

namespace DistribuidoraFaturamentoDiario.Service.Interfaces;

public interface IFaturamentoService
{
    EstatisticasFaturamentoDto ProcessarEstatisticas();
}