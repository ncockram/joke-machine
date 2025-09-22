using System.Text.Json;
using JokeMachine.Api.Models;

namespace JokeMachine.Api.Services
{
    /// <summary>
    /// Configuration for external joke API endpoints to eliminate code duplication
    /// </summary>
    public class JokeApiEndpoint
    {
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public Dictionary<string, string> Headers { get; set; } = new();
        public Func<JsonElement, Joke> ResponseParser { get; set; } = null!;
    }

    public class JokeService : IJokeService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<JokeService> _logger;
        private readonly ICacheService _cacheService;
        private readonly Random _random;
        private readonly List<JokeApiEndpoint> _apiEndpoints;

        public JokeService(HttpClient httpClient, ILogger<JokeService> logger, ICacheService cacheService)
        {
            _httpClient = httpClient;
            _logger = logger;
            _cacheService = cacheService;
            _random = new Random();
            _apiEndpoints = InitializeApiEndpoints();
        }

        public async Task<JokeResponse> GetRandomJokeAsync()
        {
            // Check cache first (with random key to avoid getting same joke repeatedly)
            string cacheKey = $"random_joke_{DateTime.UtcNow.Ticks / TimeSpan.TicksPerMinute}";
            JokeResponse? cachedJoke = await _cacheService.GetAsync<JokeResponse>(cacheKey);

            if (cachedJoke != null && cachedJoke.Success)
            {
                _logger.LogDebug("Returning cached joke");
                return cachedJoke;
            }

            // Try random API first, then fallback to others
            List<JokeApiEndpoint> endpoints = _apiEndpoints.OrderBy(x => _random.Next()).ToList();
            
            foreach (JokeApiEndpoint endpoint in endpoints)
            {
                try
                {
                    JokeResponse result = await GetJokeFromApiAsync(endpoint);
                    
                    if (result.Success)
                    {
                        // Cache successful result for 1 minute
                        await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(1));
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error getting joke from {ApiName}", endpoint.Name);
                    // Continue to next endpoint
                }
            }

            // All APIs failed
            _logger.LogError("All joke APIs failed");
            return JokeResponse.CreateError("Service Busted - Try Again Later", "all-apis");
        }

        /// <summary>
        /// Generic method to fetch joke from any configured API endpoint - eliminates duplicate HTTP logic
        /// </summary>
        private async Task<JokeResponse> GetJokeFromApiAsync(JokeApiEndpoint endpoint)
        {
            try
            {
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, endpoint.Url);
                
                // Add custom headers if specified
                foreach (KeyValuePair<string, string> header in endpoint.Headers)
                {
                    request.Headers.Add(header.Key, header.Value);
                }

                HttpResponseMessage response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                JsonElement jsonElement = JsonSerializer.Deserialize<JsonElement>(json);

                // Use endpoint-specific parser to create Joke object
                Joke joke = endpoint.ResponseParser(jsonElement);
                
                return JokeResponse.CreateSuccess(joke, endpoint.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching joke from {ApiName}", endpoint.Name);
                return JokeResponse.CreateError($"{endpoint.Name} error: {ex.Message}", endpoint.Name);
            }
        }

        /// <summary>
        /// Initialize all supported joke API endpoints with their configurations
        /// </summary>
        private List<JokeApiEndpoint> InitializeApiEndpoints()
        {
            return new List<JokeApiEndpoint>
            {
                new JokeApiEndpoint
                {
                    Name = "official-joke-api",
                    Url = "https://official-joke-api.appspot.com/random_joke",
                    Headers = new Dictionary<string, string>(),
                    ResponseParser = ParseOfficialJokeApiResponse
                },
                new JokeApiEndpoint
                {
                    Name = "icanhazdadjoke",
                    Url = "https://icanhazdadjoke.com/",
                    Headers = new Dictionary<string, string>
                    {
                        { "Accept", "application/json" },
                        { "User-Agent", "JokeMachine/1.0 (https://github.com/user/joke-machine)" }
                    },
                    ResponseParser = ParseDadJokeApiResponse
                }
            };
        }

        /// <summary>
        /// Parse response from Official Joke API - eliminates duplicate parsing logic
        /// </summary>
        private static Joke ParseOfficialJokeApiResponse(JsonElement jokeData)
        {
            return new Joke
            {
                Id = jokeData.GetProperty("id").ToString(),
                Setup = jokeData.GetProperty("setup").GetString(),
                Punchline = jokeData.GetProperty("punchline").GetString(),
                Type = jokeData.GetProperty("type").GetString() ?? "general",
                Source = "official-joke-api"
            };
        }

        /// <summary>
        /// Parse response from icanhazdadjoke API - eliminates duplicate parsing logic
        /// </summary>
        private static Joke ParseDadJokeApiResponse(JsonElement jokeData)
        {
            return new Joke
            {
                Id = jokeData.GetProperty("id").GetString() ?? Guid.NewGuid().ToString(),
                Content = jokeData.GetProperty("joke").GetString(),
                Type = "dad-joke",
                Source = "icanhazdadjoke"
            };
        }

        // Legacy methods maintained for backward compatibility
        public async Task<JokeResponse> GetJokeFromOfficialApiAsync()
        {
            JokeApiEndpoint endpoint = _apiEndpoints.First(e => e.Name == "official-joke-api");
            return await GetJokeFromApiAsync(endpoint);
        }

        public async Task<JokeResponse> GetJokeFromDadJokeApiAsync()
        {
            JokeApiEndpoint endpoint = _apiEndpoints.First(e => e.Name == "icanhazdadjoke");
            return await GetJokeFromApiAsync(endpoint);
        }
    }
}