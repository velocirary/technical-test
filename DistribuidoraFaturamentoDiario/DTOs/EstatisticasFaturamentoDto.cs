namespace DistribuidoraFaturamentoDiario.Domain.DTOs;

public record EstatisticasFaturamentoDto(
    double MenorValor, 
    double MaiorValor, 
    int DiasAcimaDaMedia,
    double MediaMensal
);