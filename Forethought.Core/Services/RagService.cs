using System.Text;
using Microsoft.Extensions.AI;

namespace Forethought.Core.Services;

/// <summary>The result of asking a question, with or without RAG.</summary>
public record RagAnswer(
    string Question,
    string Answer,
    IReadOnlyList<SearchResult> Sources,
    bool UsedRag,
    bool InsufficientEvidence);

/// <summary>
/// Retrieval-Augmented Generation: retrieves the most relevant records with
/// semantic search, adds them to the prompt, and asks the LLM to answer using
/// only that information and to cite its sources. Questions with no relevant
/// records get an "insufficient evidence" answer instead of a guess.
/// </summary>
public class RagService
{
    /// <summary>
    /// Records with a cosine distance above this are treated as not relevant.
    /// Tune this during testing (lower = stricter).
    /// </summary>
    public double RelevanceThreshold { get; set; } = 0.60;

    public int TopK { get; set; } = 5;

    public const string InsufficientEvidenceMessage =
        "I don't have enough information in my sources to answer that question reliably. " +
        "Try rephrasing it or asking about a beginner investing topic such as ETFs, TFSAs, RRSPs, fees or diversification.";

    private const string Disclaimer =
        "This is for educational purposes only and is not financial advice.";

    private readonly SemanticSearchService _search;
    private readonly IChatClient _chat;

    public RagService(SemanticSearchService search, IChatClient chat)
    {
        _search = search;
        _chat = chat;
    }

    public Task<RagAnswer> AskAsync(string question, bool useRag = true, CancellationToken cancellationToken = default) =>
        useRag ? AskWithRagAsync(question, cancellationToken) : AskWithoutRagAsync(question, cancellationToken);

    private async Task<RagAnswer> AskWithRagAsync(string question, CancellationToken ct)
    {
        Validate(question);

        // 1. Retrieve
        var results = await _search.SearchAsync(question, TopK, ct);
        var relevant = results.Where(r => r.Distance <= RelevanceThreshold).ToList();

        // 2. Insufficient evidence: don't call the LLM, don't guess
        if (relevant.Count == 0)
            return new RagAnswer(question, InsufficientEvidenceMessage, results, UsedRag: true, InsufficientEvidence: true);

        // 3. Augment the prompt with numbered sources
        var context = new StringBuilder();
        for (int i = 0; i < relevant.Count; i++)
        {
            var r = relevant[i];
            context.AppendLine($"[{i + 1}] {r.Title} (Source: {r.Source})");
            context.AppendLine(r.Content);
            context.AppendLine();
        }

        var systemPrompt = $"""
            You are Prometheus, a friendly investing tutor for beginners in the Forethought app.
            Answer the user's question using ONLY the numbered sources below.
            - Cite the sources you use with their numbers, for example [1] or [2][3].
            - If the sources do not contain enough information to answer, reply exactly:
              "{InsufficientEvidenceMessage}"
            - Do not use outside knowledge, invent facts, numbers, or recommend specific trades.
            - Use plain, beginner-friendly language and keep the answer concise.
            - Format responses using plain text without Markdown formatting, hashtags or asterisks.
            - Use clear headings, numbered lists and bullet points where appropriate.
            - End with: "{Disclaimer}"

            SOURCES:
            {context}
            """;

        // 4. Generate
        var response = await _chat.GetResponseAsync(
            [new ChatMessage(ChatRole.System, systemPrompt), new ChatMessage(ChatRole.User, question)],
            cancellationToken: ct);

        var answer = response.Text?.Trim() ?? "";
        bool insufficient = answer.Contains("don't have enough information", StringComparison.OrdinalIgnoreCase);

        return new RagAnswer(question, answer, relevant, UsedRag: true, InsufficientEvidence: insufficient);
    }

    private async Task<RagAnswer> AskWithoutRagAsync(string question, CancellationToken ct)
    {
        Validate(question);

        // Same assistant, but no retrieved sources: used to compare answers with and without RAG
        var systemPrompt = $"""
            You are Prometheus, a friendly investing tutor for beginners in the Forethought app.
            Answer the user's question in plain, beginner-friendly language and keep it concise.
            Format responses using plain text without Markdown formatting, hashtags or asterisks.
            Use clear headings, numbered lists and bullet points where appropriate.
            End with: "{Disclaimer}"
            """;

        var response = await _chat.GetResponseAsync(
            [new ChatMessage(ChatRole.System, systemPrompt), new ChatMessage(ChatRole.User, question)],
            cancellationToken: ct);

        return new RagAnswer(question, response.Text?.Trim() ?? "", [], UsedRag: false, InsufficientEvidence: false);
    }

    private static void Validate(string question)
    {
        if (string.IsNullOrWhiteSpace(question))
            throw new ArgumentException("Question cannot be empty.", nameof(question));
        if (question.Length > SemanticSearchService.MaxQueryLength)
            throw new ArgumentException($"Question must be {SemanticSearchService.MaxQueryLength} characters or fewer.", nameof(question));
    }
}
