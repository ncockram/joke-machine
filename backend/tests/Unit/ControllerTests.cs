using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using JokeMachine.Api.Controllers;
using JokeMachine.Api.Models;
using JokeMachine.Api.Services;

namespace JokeMachine.Api.Tests.Unit
{
    public class ControllerTests
    {
        #region JokesController Tests

        private readonly Mock<IJokeService> _mockJokeService;
        private readonly Mock<ILogger<JokesController>> _mockJokesLogger;
        private readonly JokesController _jokesController;

        public ControllerTests()
        {
            _mockJokeService = new Mock<IJokeService>();
            _mockJokesLogger = new Mock<ILogger<JokesController>>();
            _jokesController = new JokesController(_mockJokeService.Object, _mockJokesLogger.Object);
        }

        [Fact]
        public async Task GetRandomJoke_ShouldReturnOk_WhenServiceReturnsSuccess()
        {
            // Arrange
            Joke joke = new Joke { Content = "Test joke", Source = "test" };
            JokeResponse successResponse = JokeResponse.CreateSuccess(joke, "test-api");
            _mockJokeService.Setup(s => s.GetRandomJokeAsync()).ReturnsAsync(successResponse);

            // Act
            ActionResult<JokeResponse> result = await _jokesController.GetRandomJoke();

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
            JokeResponse returnedResponse = Assert.IsType<JokeResponse>(okResult.Value);
            Assert.True(returnedResponse.Success);
            Assert.Equal(joke.Content, returnedResponse.Data?.Content);
        }

        [Fact]
        public async Task GetRandomJoke_ShouldReturnServiceUnavailable_WhenServiceReturnsError()
        {
            // Arrange
            JokeResponse errorResponse = JokeResponse.CreateError("API down", "test-api");
            _mockJokeService.Setup(s => s.GetRandomJokeAsync()).ReturnsAsync(errorResponse);

            // Act
            ActionResult<JokeResponse> result = await _jokesController.GetRandomJoke();

            // Assert
            ObjectResult objectResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(503, objectResult.StatusCode);
        }

        [Fact]
        public async Task GetRandomJoke_WithSimulateError_ShouldReturnServiceUnavailable()
        {
            // Arrange & Act
            ActionResult<JokeResponse> result = await _jokesController.GetRandomJoke(simulateError: true);

            // Assert
            ObjectResult objectResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(503, objectResult.StatusCode);
            ErrorResponse errorResponse = Assert.IsType<ErrorResponse>(objectResult.Value);
            Assert.Contains("Simulated", errorResponse.Message);
        }

        [Fact]
        public async Task GetRandomJoke_ShouldHandleServiceException()
        {
            // Arrange
            _mockJokeService.Setup(s => s.GetRandomJokeAsync()).ThrowsAsync(new Exception("Service exception"));

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _jokesController.GetRandomJoke());
        }

        [Fact]
        public async Task GetRandomJoke_ShouldCallJokeServiceOnce()
        {
            // Arrange
            Joke joke = new Joke { Content = "Test joke" };
            JokeResponse successResponse = JokeResponse.CreateSuccess(joke, "test");
            _mockJokeService.Setup(s => s.GetRandomJokeAsync()).ReturnsAsync(successResponse);

            // Act
            await _jokesController.GetRandomJoke();

            // Assert
            _mockJokeService.Verify(s => s.GetRandomJokeAsync(), Times.Once);
        }

        #endregion

        #region HealthController Tests

        [Fact]
        public void HealthController_GetHealth_ShouldReturnHealthyStatus()
        {
            // Arrange
            HealthController healthController = new HealthController();

            // Act
            ActionResult<object> result = healthController.GetHealth();

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(okResult.Value);

            // Verify the response structure contains expected properties
            string json = System.Text.Json.JsonSerializer.Serialize(okResult.Value);
            Assert.Contains("status", json);
            Assert.Contains("Healthy", json);
            Assert.Contains("timestamp", json);
        }

        [Fact]
        public void HealthController_GetHealth_ShouldReturnOkStatus()
        {
            // Arrange
            HealthController healthController = new HealthController();

            // Act
            ActionResult<object> result = healthController.GetHealth();

            // Assert
            Assert.IsType<OkObjectResult>(result.Result);
        }

        [Fact]
        public void HealthController_Constructor_ShouldNotRequireParameters()
        {
            // Act & Assert
            HealthController controller = new HealthController();
            Assert.NotNull(controller);
        }

        #endregion

        #region Integration Tests for Both Controllers

        [Fact]
        public void Controllers_ShouldHaveApiControllerAttribute()
        {
            // Assert
            Assert.True(typeof(JokesController).GetCustomAttributes(typeof(ApiControllerAttribute), false).Length > 0);
            Assert.True(typeof(HealthController).GetCustomAttributes(typeof(ApiControllerAttribute), false).Length > 0);
        }

        [Fact]
        public void Controllers_ShouldHaveRouteAttribute()
        {
            // Assert
            Assert.True(typeof(JokesController).GetCustomAttributes(typeof(RouteAttribute), false).Length > 0);
            Assert.True(typeof(HealthController).GetCustomAttributes(typeof(RouteAttribute), false).Length > 0);
        }

        #endregion
    }
}