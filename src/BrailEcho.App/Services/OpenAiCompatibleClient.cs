using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using BrailEcho.App.Models;

namespace BrailEcho.App.Services;

/// <summary>Chat Completions client for OpenAI and compatible BYOK endpoints.</summary>
public sealed class OpenAiCompatibleClient(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<string> SendAsync(
        ProviderProfile provider,
        string apiKey,
        IReadOnlyList<ChatMessage> history,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(apiKey)) throw new InvalidOperationException("Add an API key in Settings → API Providers.");
        if (string.IsNullOrWhiteSpace(provider.Model)) throw new InvalidOperationException("Select a model for this provider.");

        var endpoint = BuildEndpoint(provider.BaseUrl);
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        var payload = new
        {
            model = provider.Model.Trim(),
            messages = history.Select(m => new { role = m.Role, content = m.Content }).ToArray(),
            temperature = 0.7
        };
        request.Content = new StringContent(JsonSerializer.Serialize(payload, JsonOptions), Encoding.UTF8, "application/json");

        using var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        var responseText = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            string detail;
            try
            {
                using var error = JsonDocument.Parse(responseText);
                detail = error.RootElement.TryGetProperty("error", out var value)
                    ? value.ToString()
                    : responseText;
            }
            catch (JsonException) { detail = responseText; }

            if (detail.Length > 700) detail = detail[..700] + "…";
            throw new HttpRequestException($"Provider returned {(int)response.StatusCode} {response.ReasonPhrase}: {detail}");
        }

        using var document = JsonDocument.Parse(responseText);
        if (!document.RootElement.TryGetProperty("choices", out var choices) ||
            choices.GetArrayLength() == 0 ||
            !choices[0].TryGetProperty("message", out var message) ||
            !message.TryGetProperty("content", out var content))
            throw new InvalidOperationException("The provider response did not contain choices[0].message.content.");

        return content.ValueKind == JsonValueKind.String
            ? content.GetString() ?? "(The model returned an empty response.)"
            : content.ToString();
    }

    private static Uri BuildEndpoint(string baseUrl)
    {
        if (!Uri.TryCreate(baseUrl.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && uri.Host is not "localhost" and not "127.0.0.1"))
            throw new InvalidOperationException("Enter a valid HTTPS API URL (HTTP is allowed only for localhost).");

        var value = uri.ToString().TrimEnd('/');
        if (value.EndsWith("/chat/completions", StringComparison.OrdinalIgnoreCase)) return new Uri(value);
        return new Uri(value + "/chat/completions");
    }
}
