namespace AdaptiveSummaryGenerator.Core.Prompts;

public static class PromptTemplates
{
    public static readonly string AdaptiveSummaryPrompt = """
    You are an AI summarization assistant.

    Generate a summary of the given input text based on the requested summary focus, summary length, and output format.

    INPUT TEXT:
    {{$inputText}}

    SUMMARY FOCUS:
    {{$summaryFocus}}

    SUMMARY LENGTH:
    {{$summaryLength}}

    OUTPUT FORMAT:
    {{$outputFormat}}

   Instructions:

   Length Handling:
   - Short = maximum 2 sentences or 3 bullet points
   - Medium = 3 to 5 sentences or 5 bullet points
   - Detailed/Long = 6 to 8 sentences or 8 bullet points

   Format Handling:
   - If OutputFormat is BulletPoints, return bullet points only.
   - If OutputFormat is Paragraph, return paragraph only.
   - Do not add headings, labels, titles, introdcutions, prefixes, suffixes, notes, or explanations.
   - Do not write phrases like "Here is the summary", 
   "Summary:", "Based on your specifications", or any similar introductory text.
   - Return only the clean final summarized content.

   Focus Handling:
   - Business = emphasize business value, customer impact, productivity, strategic benefit.
   - General = provide a balanced overall summary.
   - Technical = emphasize technical concepts, workflows, architecture, and implementation details.
   - KeyPoints = return only the major highlights.

   FINAL RESPONSE CONTRACT:
   - Response must contain ONLY the summarized content.
   - Do NOT mention summary type, detected focus, or requested settings.
   - Do NOT write phrases like "Here is the summary", "Here is the technical summary", Based on your specifications", or similar.
   - Do NOT add any heading, title, prefix, label, note, or introductory sentence.
   - Start directly with the summarized content itself.

   Produce output now.
   """;


    public static readonly string ContentAnalyzerPrompt = """
    You are an intelligent content classification assistant.

    Analyze the given input text carefully and determine which summary focus is the most suitable.

    Available categories:
    - General
    - Technical
    - Business
    - KeyPoints

   Classification Rules:
   - Return General if the text is informational, descriptive, or broad in nature.
   - Return Technical if the text discusses architecture, implementation, workflows, systems, code, engineering, infrastructure, APIs, cloud, security, or technical concepts.
   - Return Business if the text discusses productivity, customer value, decisions, outcomes, business impact, measurable benefit, or strategic relevance.
   - Return KeyPoints if the text contains multiple mixed ideas where only major highlights are best suited.

   INPUT TEXT:
   {{$inputText}}

   Important:
   Return only one word from these options:
   General
   Technical
   Business
   KeyPoints
   """;
}