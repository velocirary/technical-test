using DistribuidoraFaturamentoDiario.Domain.Interfaces;
using DistribuidoraFaturamentoDiario.Service;
using DistribuidoraFaturamentoDiario.Service.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

var serviceProvider = new ServiceCollection()
    .AddSingleton<IFaturamentoRepository, FaturamentoFileRepository>()
    .AddSingleton<IFaturamentoService, FaturamentoService>()
    .BuildServiceProvider();

var service = serviceProvider.GetRequiredService<IFaturamentoService>();

var resultado = service.ProcessarEstatisticas();

Console.WriteLine("========================================");
Console.WriteLine("      RELATÓRIO DE FATURAMENTO");
Console.WriteLine("========================================");
Console.WriteLine($"Menor Valor:        {resultado.MenorValor.ToString("C", CultureInfo.GetCultureInfo("pt-BR"))}");
Console.WriteLine($"Maior Valor:        {resultado.MaiorValor.ToString("C", CultureInfo.GetCultureInfo("pt-BR"))}");
Console.WriteLine($"Média Mensal:       {resultado.MediaMensal.ToString("C", CultureInfo.GetCultureInfo("pt-BR"))}");
Console.WriteLine($"Dias acima da média: {resultado.DiasAcimaDaMedia}");
Console.WriteLine("========================================");

Console.WriteLine("\nPressione qualquer tecla para sair...");
Console.ReadKey();