namespace JokeMachine.Api.Models
{
    public class JokeResponse
    {
        public bool Success { get; set; }
        public Joke? Data { get; set; }
        public string? Error { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string Source { get; set; } = string.Empty;

        public static JokeResponse CreateSuccess(Joke joke, string source)
        {
            return new JokeResponse
            {
                Success = true,
                Data = joke,
                Source = source
            };
        }

        public static JokeResponse CreateError(string error, string source = "")
        {
            return new JokeResponse
            {
                Success = false,
                Error = error,
                Source = source
            };
        }
    }
}