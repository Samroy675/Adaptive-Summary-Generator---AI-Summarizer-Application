using AdaptiveSummaryGenerator.UI.Models;

namespace AdaptiveSummaryGenerator.UI.Services;

public interface ISummaryService
{
    Task<SummaryResponse> GenerateSummaryAsync(SummaryRequest request);
}
