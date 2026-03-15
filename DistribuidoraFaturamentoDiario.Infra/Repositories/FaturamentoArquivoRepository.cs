using DistribuidoraFaturamentoDiario.Domain.Interfaces;
using DistribuidoraFaturamentoDiario.Domain.Models;
using System.Text.Json;

public class FaturamentoFileRepository : IFaturamentoRepository
{
    private readonly string _filePath;

    public FaturamentoFileRepository()
    {     
        _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "faturamento.json");
    }

    public IEnumerable<FaturamentoDiarioModel> ObterDados()
    {
        if (!File.Exists(_filePath))        
            throw new FileNotFoundException($"O arquivo de faturamento não foi encontrado em: {_filePath}");        

        string jsonString = File.ReadAllText(_filePath);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        return JsonSerializer.Deserialize<List<FaturamentoDiarioModel>>(jsonString, options) ?? [];
    }
}