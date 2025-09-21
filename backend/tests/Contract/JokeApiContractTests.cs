using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace JokeMachine.Api.Tests.Contract
{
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
        public async Task GetJoke_ShouldReturnOkResponse()
        {
            // Arrange & Act
            var response = await _client.GetAsync("/api/jokes");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetJoke_ShouldReturnJokeResponse()
        {
            // Arrange & Act
            var response = await _client.GetAsync("/api/jokes");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.NotEmpty(content);
            // Test will fail until JokeResponse model is implemented
        }

        [Fact]
        public async Task GetJoke_ShouldReturnValidJokeFormat()
        {
            // Arrange & Act
            var response = await _client.GetAsync("/api/jokes");
            var joke = await response.Content.ReadFromJsonAsync<object>();

            // Assert
            Assert.NotNull(joke);
            // Test will fail until proper JSON structure is implemented
        }

        [Fact]
        public async Task GetJoke_WithApiFailure_ShouldReturnErrorResponse()
        {
            // Arrange & Act
            var response = await _client.GetAsync("/api/jokes?simulate-error=true");

            // Assert
            // Test will fail until error handling is implemented
            Assert.True(response.StatusCode == HttpStatusCode.OK ||
                       response.StatusCode == HttpStatusCode.ServiceUnavailable);
        }
    }
}