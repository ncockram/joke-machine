using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using Xunit;
using Xunit.Abstractions;

namespace JokeMachine.Api.Tests.Performance
{
    public class ApiPerformanceTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;
        private readonly ITestOutputHelper _output;

        public ApiPerformanceTests(WebApplicationFactory<Program> factory, ITestOutputHelper output)
        {
            _factory = factory;
            _output = output;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task GetRandomJoke_ShouldRespondWithin500ms()
        {
            // Arrange
            Stopwatch stopwatch = new Stopwatch();
            const int maxResponseTimeMs = 500;

            // Act
            stopwatch.Start();
            HttpResponseMessage response = await _client.GetAsync("/api/jokes");
            stopwatch.Stop();

            // Assert
            _output.WriteLine($"Random joke API response time: {stopwatch.ElapsedMilliseconds}ms");
            Assert.True(response.IsSuccessStatusCode, "API should return success status");
            Assert.True(stopwatch.ElapsedMilliseconds < maxResponseTimeMs,
                $"Response time should be less than {maxResponseTimeMs}ms, actual: {stopwatch.ElapsedMilliseconds}ms");
        }

        [Fact]
        public async Task HealthCheck_ShouldRespondWithin100ms()
        {
            // Arrange
            Stopwatch stopwatch = new Stopwatch();
            const int maxResponseTimeMs = 100;

            // Act
            stopwatch.Start();
            HttpResponseMessage response = await _client.GetAsync("/Health");
            stopwatch.Stop();

            // Assert
            _output.WriteLine($"Health check response time: {stopwatch.ElapsedMilliseconds}ms");
            Assert.True(response.IsSuccessStatusCode, "Health check should return success status");
            Assert.True(stopwatch.ElapsedMilliseconds < maxResponseTimeMs,
                $"Health check response time should be less than {maxResponseTimeMs}ms, actual: {stopwatch.ElapsedMilliseconds}ms");
        }

        [Fact]
        public async Task GetRandomJoke_ConcurrentRequests_ShouldHandleLoad()
        {
            // Arrange
            const int concurrentRequests = 10;
            const int maxAverageResponseTimeMs = 1000;
            List<Task<(long elapsedMs, bool success)>> tasks = new List<Task<(long, bool)>>();

            // Act
            for (int i = 0; i < concurrentRequests; i++)
            {
                tasks.Add(MakeTimedRequest("/api/jokes"));
            }

            (long elapsedMs, bool success)[] results = await Task.WhenAll(tasks);

            // Assert
            long totalElapsed = results.Sum(r => r.elapsedMs);
            double averageResponseTime = (double)totalElapsed / concurrentRequests;
            int successfulRequests = results.Count(r => r.success);

            _output.WriteLine($"Concurrent requests: {concurrentRequests}");
            _output.WriteLine($"Successful requests: {successfulRequests}");
            _output.WriteLine($"Average response time: {averageResponseTime:F2}ms");
            _output.WriteLine($"Max response time: {results.Max(r => r.elapsedMs)}ms");
            _output.WriteLine($"Min response time: {results.Min(r => r.elapsedMs)}ms");

            Assert.True(successfulRequests >= concurrentRequests * 0.9,
                $"At least 90% of requests should succeed. Actual: {successfulRequests}/{concurrentRequests}");
            Assert.True(averageResponseTime < maxAverageResponseTimeMs,
                $"Average response time should be less than {maxAverageResponseTimeMs}ms, actual: {averageResponseTime:F2}ms");
        }

        [Fact]
        public async Task GetRandomJoke_MultipleCalls_ShouldBenefit_FromCaching()
        {
            // Arrange
            const int numberOfCalls = 5;
            List<long> responseTimes = new List<long>();

            // Act - Make multiple calls to test caching behavior
            for (int i = 0; i < numberOfCalls; i++)
            {
                Stopwatch stopwatch = Stopwatch.StartNew();
                HttpResponseMessage response = await _client.GetAsync("/api/jokes");
                stopwatch.Stop();

                Assert.True(response.IsSuccessStatusCode);
                responseTimes.Add(stopwatch.ElapsedMilliseconds);

                _output.WriteLine($"Call {i + 1}: {stopwatch.ElapsedMilliseconds}ms");

                // Small delay between requests
                await Task.Delay(100);
            }

            // Assert
            double averageResponseTime = responseTimes.Average();
            long maxResponseTime = responseTimes.Max();
            long minResponseTime = responseTimes.Min();

            _output.WriteLine($"Average response time: {averageResponseTime:F2}ms");
            _output.WriteLine($"Max response time: {maxResponseTime}ms");
            _output.WriteLine($"Min response time: {minResponseTime}ms");

            // At least some calls should be relatively fast (indicating caching or efficient processing)
            Assert.True(minResponseTime < 100, "At least one call should be very fast (indicating caching or efficient processing)");
            Assert.True(averageResponseTime < 500, "Average response time should be reasonable");
        }

        [Fact]
        public async Task Api_ShouldHandle_RapidSequentialRequests()
        {
            // Arrange
            const int requestCount = 20;
            const int maxTotalTimeMs = 10000; // 10 seconds for 20 requests
            Stopwatch totalTime = Stopwatch.StartNew();
            List<bool> results = new List<bool>();

            // Act
            for (int i = 0; i < requestCount; i++)
            {
                try
                {
                    HttpResponseMessage response = await _client.GetAsync("/api/jokes");
                    results.Add(response.IsSuccessStatusCode);
                }
                catch
                {
                    results.Add(false);
                }
            }

            totalTime.Stop();

            // Assert
            int successfulRequests = results.Count(r => r);
            double successRate = (double)successfulRequests / requestCount * 100;

            _output.WriteLine($"Total time for {requestCount} sequential requests: {totalTime.ElapsedMilliseconds}ms");
            _output.WriteLine($"Success rate: {successRate:F1}% ({successfulRequests}/{requestCount})");
            _output.WriteLine($"Average time per request: {(double)totalTime.ElapsedMilliseconds / requestCount:F2}ms");

            Assert.True(totalTime.ElapsedMilliseconds < maxTotalTimeMs,
                $"Total time should be less than {maxTotalTimeMs}ms, actual: {totalTime.ElapsedMilliseconds}ms");
            Assert.True(successRate >= 95.0,
                $"Success rate should be at least 95%, actual: {successRate:F1}%");
        }

        private async Task<(long elapsedMs, bool success)> MakeTimedRequest(string endpoint)
        {
            try
            {
                Stopwatch stopwatch = Stopwatch.StartNew();
                HttpResponseMessage response = await _client.GetAsync(endpoint);
                stopwatch.Stop();

                return (stopwatch.ElapsedMilliseconds, response.IsSuccessStatusCode);
            }
            catch
            {
                return (0, false);
            }
        }
    }
}