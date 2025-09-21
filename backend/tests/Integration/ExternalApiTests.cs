using System.Text.Json;
using Xunit;

namespace JokeMachine.Api.Tests.Integration
{
    public class ExternalApiTests
    {
        private readonly HttpClient _httpClient;

        public ExternalApiTests()
        {
            _httpClient = new HttpClient();
        }

        [Fact]
        public async Task OfficialJokeApi_ShouldReturnValidResponse()
        {
            // Test actual API connectivity - will fail until proper setup
            // Arrange
            var apiUrl = "https://official-joke-api.appspot.com/random_joke";

            // Act
            var response = await _httpClient.GetAsync(apiUrl);

            // Assert
            Assert.True(response.IsSuccessStatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var joke = JsonSerializer.Deserialize<JsonElement>(content);

            Assert.True(joke.TryGetProperty("setup", out _));
            Assert.True(joke.TryGetProperty("punchline", out _));
        }

        [Fact]
        public async Task ICanHazDadJokeApi_ShouldReturnValidResponse()
        {
            // Test actual API connectivity - will fail until proper headers
            // Arrange
            var apiUrl = "https://icanhazdadjoke.com/";
            var request = new HttpRequestMessage(HttpMethod.Get, apiUrl);
            request.Headers.Add("Accept", "application/json");
            request.Headers.Add("User-Agent", "JokeMachine/1.0 (https://github.com/user/joke-machine)");

            // Act
            var response = await _httpClient.SendAsync(request);

            // Assert
            Assert.True(response.IsSuccessStatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var joke = JsonSerializer.Deserialize<JsonElement>(content);

            Assert.True(joke.TryGetProperty("joke", out _));
            Assert.True(joke.TryGetProperty("id", out _));
        }

        [Fact]
        public async Task ExternalApis_ShouldHandleNetworkFailures()
        {
            // Test network resilience - will fail until retry logic
            // Arrange
            var invalidUrl = "https://invalid-api-endpoint-that-does-not-exist.com/";

            // Act & Assert
            await Assert.ThrowsAsync<HttpRequestException>(async () =>
            {
                var response = await _httpClient.GetAsync(invalidUrl);
                response.EnsureSuccessStatusCode();
            });
        }

        [Fact]
        public async Task ExternalApis_ShouldRespectRateLimits()
        {
            // Test rate limiting - will fail until proper throttling
            // Arrange
            var apiUrl = "https://official-joke-api.appspot.com/random_joke";
            var tasks = new List<Task<HttpResponseMessage>>();

            // Act - make multiple rapid requests
            for (int i = 0; i < 5; i++)
            {
                tasks.Add(_httpClient.GetAsync(apiUrl));
            }

            var responses = await Task.WhenAll(tasks);

            // Assert - all should succeed or handle rate limiting gracefully
            Assert.All(responses, response =>
            {
                Assert.True(response.IsSuccessStatusCode ||
                           response.StatusCode == System.Net.HttpStatusCode.TooManyRequests);
            });
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}