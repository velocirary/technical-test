using DistribuidoraFaturamentoDiario.Domain.Models;

namespace DistribuidoraFaturamentoDiario.Domain.Interfaces;

public interface IFaturamentoRepository
{
    IEnumerable<FaturamentoDiarioModel> ObterDados();
}