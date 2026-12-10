namespace NexusCRM.Application.Common.Interfaces;

public interface IGeminiService
{
    Task<string> GenerateContentAsync(string prompt, CancellationToken ct = default);
}