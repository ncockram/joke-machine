namespace JokeMachine.Api.Models
{
    public class Joke
    {
        public string Id { get; set; } = string.Empty;
        public string? Setup { get; set; }
        public string? Punchline { get; set; }
        public string? Content { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public DateTime RetrievedAt { get; set; } = DateTime.UtcNow;

        // For setup/punchline jokes (Official Joke API)
        public bool IsSetupPunchline => !string.IsNullOrEmpty(Setup) && !string.IsNullOrEmpty(Punchline);

        // For single-line jokes (icanhazdadjoke)
        public bool IsSingleLine => !string.IsNullOrEmpty(Content);

        public string GetDisplayText()
        {
            if (IsSetupPunchline)
                return $"{Setup}\n{Punchline}";
            if (IsSingleLine)
                return Content!;
            return "No joke content available";
        }
    }
}