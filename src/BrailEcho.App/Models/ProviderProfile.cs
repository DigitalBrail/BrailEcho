namespace BrailEcho.App.Models;

public sealed class ProviderProfile
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "OpenAI";
    public string BaseUrl { get; set; } = "https://api.openai.com/v1";
    public string Model { get; set; } = "gpt-4.1-mini";
    public string SecretId { get; set; } = "";
}

public sealed class AppSettings
{
    public List<ProviderProfile> Providers { get; set; } = [];
    public string? ActiveProviderId { get; set; }
    public bool SpeakResponses { get; set; } = true;
    public bool PushToTalkEnabled { get; set; }
    public bool WakeWordEnabled { get; set; }
}
