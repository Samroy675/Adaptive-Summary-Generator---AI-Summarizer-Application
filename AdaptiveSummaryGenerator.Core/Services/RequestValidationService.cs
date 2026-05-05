using AdaptiveSummaryGenerator.Core.Interfaces;
using AdaptiveSummaryGenerator.Core.Models.Requests;

namespace AdaptiveSummaryGenerator.Core.Services
{
    public class RequestValidationService : IRequestValidationService
    {
        public void Validate(SummaryGenerationRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrWhiteSpace(request.InputText))
                throw new ArgumentException("Input text is required.");

            if (request.InputText.Length < 15)
                throw new ArgumentException("Please provide more descriptive content for summarization.");

            if (request.InputText.Length > 10000)
                throw new ArgumentException("Input text exceeds maximum allowed limit.");
        }
    }
}