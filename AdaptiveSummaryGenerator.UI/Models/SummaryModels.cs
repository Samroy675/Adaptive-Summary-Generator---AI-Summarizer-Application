namespace AdaptiveSummaryGenerator.UI.Models;

public class SummaryRequest
{
    public string InputText { get; set; } = string.Empty;
    public string SummaryLength { get; set; } = "Medium";  
    public string SummaryFocus { get; set; } = "Auto";     
    public string OutputFormat { get; set; } = "Paragraph";
}

public class SummaryResponse
{
    public string GeneratedSummary { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public string DetectedFocus { get; set; } = string.Empty;
    public string LengthUsed { get; set; } = string.Empty;
    public string FormatUsed { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; } = DateTime.Now;
}

public class ThoughtStep
{
    public string State { get; set; } = "idle"; // idle | active | done
    public string Html { get; set; } = string.Empty;
}
