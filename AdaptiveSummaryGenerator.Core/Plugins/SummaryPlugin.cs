using AdaptiveSummaryGenerator.Core.Prompts;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.ComponentModel;

namespace AdaptiveSummaryGenerator.Core.Plugins;

public class SummaryPlugin
{
    private readonly Kernel _kernel;
    private readonly ILogger<SummaryPlugin> _logger;

    public SummaryPlugin(Kernel kernel, ILogger<SummaryPlugin> logger)
    {
        _kernel = kernel;
        _logger = logger;
    }

    [KernelFunction("GenerateAdaptiveSummary")]
    [Description("Generates a summary dynamically based on summary focus, length and output format.")]
    public async Task<string> GenerateAdaptiveSummaryAsync(
        string inputText,
        string summaryFocus,
        string summaryLength,
        string outputFormat)
    {
        _logger.LogInformation("Executing adaptive summarization plugin for Focus: {Focus}", summaryFocus);

        var args = new KernelArguments
        {
            ["inputText"] = inputText,
            ["summaryFocus"] = summaryFocus,
            ["summaryLength"] = summaryLength,
            ["outputFormat"] = outputFormat
        };

        return await ExecutePromptAsync(PromptTemplates.AdaptiveSummaryPrompt, args);
    }

    [KernelFunction("AnalyzeContentNature")]
    [Description("Analyzes the input text and returns the most suitable summary focus category.")]
    public async Task<string> AnalyzeContentNatureAsync(string inputText)
    {
        _logger.LogInformation("Content analyzer invoked for automatic focus detection.");
        _logger.LogInformation("Analyzing semantic nature of incoming text...");

        var args = new KernelArguments
        {
            ["inputText"] = inputText
        };

        var settings = new OpenAIPromptExecutionSettings
        {
            Temperature = 0.0,
            TopP = 0.5,
            MaxTokens = 20
        };

        args.ExecutionSettings = new Dictionary<string, PromptExecutionSettings>
        {
            ["default"] = settings
        };

        var result = await _kernel.InvokePromptAsync(PromptTemplates.ContentAnalyzerPrompt, args);

        _logger.LogInformation("Raw analyzer model response: {AnalyzerResponse}", result.GetValue<string>());

        var detectedFocus = result.GetValue<string>()?.Trim() ?? "General";

        _logger.LogInformation("Detected Summary Focus from Analyzer: {Focus}", detectedFocus);

        return detectedFocus;
    }

    private async Task<string> ExecutePromptAsync(string template, KernelArguments args)
    {
        var settings = new OpenAIPromptExecutionSettings
        {
            Temperature = 0.1,
            TopP = 0.8
        };

        args.ExecutionSettings = new Dictionary<string, PromptExecutionSettings>
        {
            ["default"] = settings
        };

        var result = await _kernel.InvokePromptAsync(template, args);

        _logger.LogInformation("Raw response from kernel: {Response}", result.GetValue<string>());
        _logger.LogInformation("Summary generated successfully.");

        return result.GetValue<string>() ?? string.Empty;
    }
}