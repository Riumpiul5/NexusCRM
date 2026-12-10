using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NexusCRM.Application.Common.Interfaces;

namespace NexusCRM.Infrastructure.Services;

public class GeminiService : IGeminiService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;
    private readonly ILogger<GeminiService> _logger;

    public GeminiService(HttpClient httpClient, IConfiguration config, ILogger<GeminiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        
        // Membaca konfigurasi dengan aman
        _apiKey = config["Gemini:ApiKey"] ?? string.Empty;
        _model = config["Gemini:Model"] ?? "gemini-1.5-flash";
    }

    public async Task<string> GenerateContentAsync(string prompt, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_apiKey) || _apiKey == "MASUKKAN_API_KEY_GEMINI_ANDA_DI_SINI")
        {
            return "⚠️ Konfigurasi Error: API Key Gemini belum diisi. Buka file appsettings.json dan isi bagian 'Gemini:ApiKey'.";
        }

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";

        var payload = new
        {
            contents = new[]
            {
                new { parts = new[] { new { text = prompt } } }
            }
        };

        var jsonPayload = JsonSerializer.Serialize(payload);
        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        try
        {
            var response = await _httpClient.PostAsync(url, content, ct);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync(ct);
                _logger.LogError("Gemini API Error: {StatusCode} - {Body}", response.StatusCode, errorBody);
                return $"⚠️ API Error ({response.StatusCode}): Gagal menghubungi Gemini. Periksa log server.";
            }

            var responseString = await response.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(responseString);
            
            var text = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return text ?? "Maaf, respons kosong.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception saat memanggil Gemini API");
            return "⚠️ Terjadi kesalahan koneksi ke AI.";
        }
    }
}