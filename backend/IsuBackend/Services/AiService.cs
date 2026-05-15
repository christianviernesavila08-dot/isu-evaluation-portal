using IsuBackend.Models;

namespace IsuBackend.Services;

public class AiService
{
    private readonly string _ApiKey;

    public AiService(IConfiguration configuration)
    {
        _ApiKey = configuration["API_KEY"] ?? string.Empty;
    }

    public bool IsEnabled => !string.IsNullOrWhiteSpace(_ApiKey);

    public Task<string> GenerateManagementSummaryAsync(List<EvaluationRecord> records)
    {
        if (!IsEnabled)
        {
            return Task.FromResult(" key is not configured on the backend.");
        }

    
        return Task.FromResult("summary generation is not yet implemented on the backend.");
    }
}
