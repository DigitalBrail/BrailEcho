using System.Collections.ObjectModel;

namespace BrailEcho.App.Models;

public sealed class ConversationSession
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Title { get; set; } = "New conversation";
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.Now;
    public List<ChatMessage> Messages { get; set; } = [];

    public override string ToString() => Title;
}
