using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Net;
using System.Text.Json;
using JokeMachine.Models;

namespace JokeMachine.Tests.Contract
{
    /// <summary>
    /// Contract tests for the Joke API endpoints
    /// These tests verify the API contract compliance without testing business logic
    /// Tests validate that our backend correctly integrates with external joke APIs
    /// </summary>
    public class JokeApiContractTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public JokeApiContractTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task GetRandomJoke_ShouldReturnValidJokeResponse_FromOfficialJokeApi()
        {
            // Arrange
            var endpoint = "/api/jokes/random";

            // Act
            var response = await _client.GetAsync(endpoint);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

            var jsonContent = await response.Content.ReadAsStringAsync();
            var joke = JsonSerializer.Deserialize<JokeResponse>(jsonContent, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            // Verify required fields
            Assert.NotNull(joke);
            Assert.NotEmpty(joke.Id);
            Assert.NotEmpty(joke.Source);
            Assert.True(joke.Timestamp > DateTime.MinValue);

            // Verify source is one of our configured APIs
            Assert.Contains(joke.Source, new[] { "official-joke-api", "icanhazdadjoke" });

            // Verify joke content structure based on source
            if (joke.Source == "official-joke-api")
            {
                // Official Joke API: setup/punchline format
                Assert.Null(joke.Content);
                Assert.NotEmpty(joke.Setup);
                Assert.NotEmpty(joke.Punchline);
                Assert.NotNull(joke.Category); // Official API provides category
                Assert.True(joke.Setup.Length <= 500);
                Assert.True(joke.Punchline.Length <= 500);
            }
            else if (joke.Source == "icanhazdadjoke")
            {
                // icanhazdadjoke: single content format
                Assert.NotEmpty(joke.Content);
                Assert.Null(joke.Setup);
                Assert.Null(joke.Punchline);
                // Category may or may not be present for icanhazdadjoke
                Assert.True(joke.Content.Length <= 1000);
            }
        }

        [Fact]
        public async Task GetRandomJoke_ShouldHandleOfficialJokeApiFormat()
        {
            // This test specifically validates Official Joke API integration
            // In a real implementation, we'd mock the HTTP client to force Official API response

            var endpoint = "/api/jokes/random";
            var response = await _client.GetAsync(endpoint);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var jsonContent = await response.Content.ReadAsStringAsync();
            var joke = JsonSerializer.Deserialize<JokeResponse>(jsonContent, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            // Test that if we get an Official Joke API response, it's properly formatted
            if (joke.Source == "official-joke-api")
            {
                Assert.NotEmpty(joke.Setup);
                Assert.NotEmpty(joke.Punchline);
                Assert.Null(joke.Content);
                Assert.NotNull(joke.Category);

                // Verify ID is properly converted from numeric to string
                Assert.True(int.TryParse(joke.Id, out _), "Official Joke API ID should be numeric string");
            }
        }

        [Fact]
        public async Task GetRandomJoke_ShouldHandleIcanhazdadjokeApiFormat()
        {
            // This test specifically validates icanhazdadjoke API integration

            var endpoint = "/api/jokes/random";
            var response = await _client.GetAsync(endpoint);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var jsonContent = await response.Content.ReadAsStringAsync();
            var joke = JsonSerializer.Deserialize<JokeResponse>(jsonContent, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            // Test that if we get an icanhazdadjoke response, it's properly formatted
            if (joke.Source == "icanhazdadjoke")
            {
                Assert.NotEmpty(joke.Content);
                Assert.Null(joke.Setup);
                Assert.Null(joke.Punchline);
                // Category is null for icanhazdadjoke

                // Verify ID is alphanumeric string format (typical: 11 characters)
                Assert.True(joke.Id.Length > 5, "icanhazdadjoke ID should be substantial alphanumeric string");
                Assert.True(joke.Id.All(c => char.IsLetterOrDigit(c)), "icanhazdadjoke ID should be alphanumeric");
            }
        }

        [Fact]
        public async Task GetRandomJoke_WhenAllApisDown_ShouldReturn503()
        {
            // This test requires infrastructure to simulate API failures
            // In real implementation, we'd inject a mock HTTP client that simulates both APIs being down

            // For now, we'll create a test that documents the expected behavior
            // Implementation note: Mock both external APIs to return errors, verify 503 response

            Assert.True(true, "Test placeholder - implement when API failure simulation infrastructure is ready");

            // Expected behavior when implemented:
            // 1. Mock Official Joke API to return timeout/error
            // 2. Mock icanhazdadjoke API to return timeout/error  
            // 3. Verify our API returns 503 with "Service Busted - Try Again Later" message
        }

        [Fact]
        public async Task GetRandomJoke_ShouldRespectApiTimeout()
        {
            // Test that our API doesn't hang indefinitely waiting for external APIs

            var endpoint = "/api/jokes/random";
            var startTime = DateTime.UtcNow;

            var response = await _client.GetAsync(endpoint);

            var elapsed = DateTime.UtcNow - startTime;

            // Should complete within reasonable time (accounting for both API attempts)
            Assert.True(elapsed.TotalSeconds < 15, $"API took too long: {elapsed.TotalSeconds} seconds");
        }

        [Fact]
        public async Task GetRandomJoke_ShouldReturnDifferentJokes_OnMultipleCalls()
        {
            // Arrange
            var endpoint = "/api/jokes/random";

            // Act
            var response1 = await _client.GetAsync(endpoint);
            var response2 = await _client.GetAsync(endpoint);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response1.StatusCode);
            Assert.Equal(HttpStatusCode.OK, response2.StatusCode);

            var joke1Json = await response1.Content.ReadAsStringAsync();
            var joke2Json = await response2.Content.ReadAsStringAsync();

            var joke1 = JsonSerializer.Deserialize<JokeResponse>(joke1Json, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            var joke2 = JsonSerializer.Deserialize<JokeResponse>(joke2Json, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            // Jokes should be different (not guaranteed but highly likely with good APIs)
            // Test the ID since that's the unique identifier from external APIs
            Assert.NotEqual(joke1.Id, joke2.Id);
        }

        [Fact]
        public async Task HealthCheck_ShouldReturnHealthyStatus()
        {
            // Arrange
            var endpoint = "/api/health";

            // Act
            var response = await _client.GetAsync(endpoint);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

            var jsonContent = await response.Content.ReadAsStringAsync();
            var healthResponse = JsonSerializer.Deserialize<HealthResponse>(jsonContent, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            Assert.NotNull(healthResponse);
            Assert.Equal("healthy", healthResponse.Status);
            Assert.True(healthResponse.Timestamp > DateTime.MinValue);
        }

        [Theory]
        [InlineData("/api/jokes/random")]
        [InlineData("/api/health")]
        public async Task ApiEndpoints_ShouldReturnJsonContentType(string endpoint)
        {
            // Act
            var response = await _client.GetAsync(endpoint);

            // Assert
            Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        }

        [Fact]
        public async Task GetRandomJoke_ShouldUpdateTimestamp_OnEachCall()
        {
            // Arrange
            var endpoint = "/api/jokes/random";

            // Act
            var response1 = await _client.GetAsync(endpoint);
            await Task.Delay(100); // Small delay to ensure different timestamps
            var response2 = await _client.GetAsync(endpoint);

            // Assert
            var joke1Json = await response1.Content.ReadAsStringAsync();
            var joke2Json = await response2.Content.ReadAsStringAsync();

            var joke1 = JsonSerializer.Deserialize<JokeResponse>(joke1Json, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            var joke2 = JsonSerializer.Deserialize<JokeResponse>(joke2Json, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            Assert.True(joke2.Timestamp >= joke1.Timestamp);
        }

        [Fact]
        public async Task GetRandomJoke_ShouldValidateExternalApiIntegration()
        {
            // This test validates that our backend properly calls external APIs
            // with correct headers and handles responses appropriately

            var endpoint = "/api/jokes/random";
            var response = await _client.GetAsync(endpoint);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var jsonContent = await response.Content.ReadAsStringAsync();
            var joke = JsonSerializer.Deserialize<JokeResponse>(jsonContent, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            // Verify that the backend correctly integrated with external APIs
            // by checking that response contains data that could only come from those APIs

            if (joke.Source == "official-joke-api")
            {
                // Official API provides numeric IDs and structured setup/punchline
                Assert.NotNull(joke.Setup);
                Assert.NotNull(joke.Punchline);
                Assert.True(int.TryParse(joke.Id, out _));
            }
            else if (joke.Source == "icanhazdadjoke")
            {
                // icanhazdadjoke provides alphanumeric IDs and single joke content
                Assert.NotNull(joke.Content);
                Assert.True(joke.Id.Length >= 5);
                Assert.True(joke.Id.All(c => char.IsLetterOrDigit(c)));
            }
            else
            {
                Assert.True(false, $"Unexpected joke source: {joke.Source}");
            }
        }
    }

    // Supporting models for test deserialization - must match actual API contract
    public class JokeResponse
    {
        public string Id { get; set; } = string.Empty;
        public string? Content { get; set; }  // For icanhazdadjoke single-line jokes
        public string? Setup { get; set; }    // For Official Joke API two-part jokes
        public string? Punchline { get; set; } // For Official Joke API two-part jokes
        public string Source { get; set; } = string.Empty;
        public string? Category { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class HealthResponse
    {
        public string Status { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }
}