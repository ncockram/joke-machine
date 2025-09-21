using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace JokeMachine.Api.Tests.Contract
{
    public class HealthCheckContractTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public HealthCheckContractTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task HealthCheck_ShouldReturnOk()
        {
            // Arrange & Act
            var response = await _client.GetAsync("/health");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task HealthCheck_ShouldReturnHealthyStatus()
        {
            // Arrange & Act
            var response = await _client.GetAsync("/health");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Contains("Healthy", content);
            // Test will fail until health endpoint is implemented
        }

        [Fact]
        public async Task HealthCheck_ShouldReturnJsonContentType()
        {
            // Arrange & Act
            var response = await _client.GetAsync("/health");

            // Assert
            Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
            // Test will fail until proper content type is set
        }

        [Fact]
        public async Task HealthCheck_ShouldReturnTimestamp()
        {
            // Arrange & Act
            var response = await _client.GetAsync("/health");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Contains("timestamp", content.ToLower());
            // Test will fail until timestamp is included in response
        }
    }
}