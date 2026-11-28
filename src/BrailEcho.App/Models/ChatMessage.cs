namespace BrailEcho.App.Models;

public sealed record ChatMessage(string Role, string Content, DateTimeOffset CreatedAt)
{
    public static ChatMessage User(string content) => new("user", content, DateTimeOffset.Now);
    public static ChatMessage Assistant(string content) => new("assistant", content, DateTimeOffset.Now);
}
