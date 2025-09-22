using Xunit;
using JokeMachine.Api.Models;

namespace JokeMachine.Api.Tests.Unit
{
    public class ModelTests
    {
        #region Joke Model Tests

        [Fact]
        public void Joke_Constructor_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            string setup = "Why don't scientists trust atoms?";
            string punchline = "Because they make up everything!";
            string source = "test";

            // Act
            var joke = new Joke
            {
                Setup = setup,
                Punchline = punchline,
                Source = source
            };

            // Assert
            Assert.Equal(setup, joke.Setup);
            Assert.Equal(punchline, joke.Punchline);
            Assert.Equal(source, joke.Source);
            Assert.True(joke.IsSetupPunchline);
            Assert.False(joke.IsSingleLine);
        }

        [Fact]
        public void Joke_SingleLineJoke_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            string content = "I told my wife she was drawing her eyebrows too high. She looked surprised.";
            string source = "dadjoke";

            // Act
            var joke = new Joke
            {
                Content = content,
                Source = source
            };

            // Assert
            Assert.Equal(content, joke.Content);
            Assert.Equal(source, joke.Source);
            Assert.False(joke.IsSetupPunchline);
            Assert.True(joke.IsSingleLine);
        }

        [Fact]
        public void Joke_IsSetupPunchline_ShouldReturnTrue_WhenBothSetupAndPunchlineExist()
        {
            // Arrange
            var joke = new Joke
            {
                Setup = "Setup",
                Punchline = "Punchline"
            };

            // Act & Assert
            Assert.True(joke.IsSetupPunchline);
        }

        [Fact]
        public void Joke_IsSetupPunchline_ShouldReturnFalse_WhenSetupOrPunchlineMissing()
        {
            // Arrange
            var jokeWithoutSetup = new Joke { Punchline = "Punchline" };
            var jokeWithoutPunchline = new Joke { Setup = "Setup" };

            // Act & Assert
            Assert.False(jokeWithoutSetup.IsSetupPunchline);
            Assert.False(jokeWithoutPunchline.IsSetupPunchline);
        }

        [Fact]
        public void Joke_IsSingleLine_ShouldReturnTrue_WhenContentExists()
        {
            // Arrange
            var joke = new Joke { Content = "Single line joke" };

            // Act & Assert
            Assert.True(joke.IsSingleLine);
        }

        [Fact]
        public void Joke_IsSingleLine_ShouldReturnFalse_WhenContentEmpty()
        {
            // Arrange
            var joke = new Joke { Content = "" };

            // Act & Assert
            Assert.False(joke.IsSingleLine);
        }

        [Fact]
        public void Joke_GetDisplayText_ShouldReturnSetupAndPunchline_WhenIsSetupPunchline()
        {
            // Arrange
            string setup = "Why don't scientists trust atoms?";
            string punchline = "Because they make up everything!";
            var joke = new Joke { Setup = setup, Punchline = punchline };

            // Act
            string displayText = joke.GetDisplayText();

            // Assert
            Assert.Equal($"{setup}\n{punchline}", displayText);
        }

        [Fact]
        public void Joke_GetDisplayText_ShouldReturnContent_WhenIsSingleLine()
        {
            // Arrange
            string content = "I told my wife she was drawing her eyebrows too high. She looked surprised.";
            var joke = new Joke { Content = content };

            // Act
            string displayText = joke.GetDisplayText();

            // Assert
            Assert.Equal(content, displayText);
        }

        [Fact]
        public void Joke_GetDisplayText_ShouldReturnNoJokeMessage_WhenNoContent()
        {
            // Arrange
            var joke = new Joke();

            // Act
            string displayText = joke.GetDisplayText();

            // Assert
            Assert.Equal("No joke content available", displayText);
        }

        #endregion

        #region JokeResponse Model Tests

        [Fact]
        public void JokeResponse_CreateSuccess_ShouldReturnSuccessResponse()
        {
            // Arrange
            Joke joke = new Joke { Content = "Test joke", Source = "test" };
            string source = "test-api";

            // Act
            JokeResponse response = JokeResponse.CreateSuccess(joke, source);

            // Assert
            Assert.True(response.Success);
            Assert.Equal(joke, response.Data);
            Assert.Null(response.Error);
            Assert.Equal(source, response.Source);
        }

        [Fact]
        public void JokeResponse_CreateError_ShouldReturnErrorResponse()
        {
            // Arrange
            string errorMessage = "API unavailable";
            string source = "test-api";

            // Act
            JokeResponse response = JokeResponse.CreateError(errorMessage, source);

            // Assert
            Assert.False(response.Success);
            Assert.Null(response.Data);
            Assert.Equal(errorMessage, response.Error);
            Assert.Equal(source, response.Source);
        }

        [Fact]
        public void JokeResponse_CreateError_WithDefaultSource_ShouldWork()
        {
            // Arrange
            string errorMessage = "Unknown error";

            // Act
            JokeResponse response = JokeResponse.CreateError(errorMessage);

            // Assert
            Assert.False(response.Success);
            Assert.Null(response.Data);
            Assert.Equal(errorMessage, response.Error);
            Assert.Equal(string.Empty, response.Source);
        }

        #endregion

        #region ErrorResponse Model Tests

        [Fact]
        public void ErrorResponse_Create_ShouldSetAllProperties()
        {
            // Arrange
            string message = "Test error";
            int statusCode = 400;
            string details = "Test details";
            string traceId = "test-trace-123";

            // Act
            var errorResponse = ErrorResponse.Create(message, statusCode, details, traceId);

            // Assert
            Assert.Equal(message, errorResponse.Message);
            Assert.Equal(statusCode, errorResponse.StatusCode);
            Assert.Equal(details, errorResponse.Details);
            Assert.Equal(traceId, errorResponse.TraceId);
            Assert.True(errorResponse.Timestamp <= DateTime.UtcNow);
            Assert.True(errorResponse.Timestamp > DateTime.UtcNow.AddMinutes(-1));
        }

        [Fact]
        public void ErrorResponse_Create_WithMinimalParameters_ShouldWork()
        {
            // Arrange
            string message = "Minimal error";
            int statusCode = 500;

            // Act
            var errorResponse = ErrorResponse.Create(message, statusCode);

            // Assert
            Assert.Equal(message, errorResponse.Message);
            Assert.Equal(statusCode, errorResponse.StatusCode);
            Assert.Null(errorResponse.Details);
            Assert.Null(errorResponse.TraceId);
        }

        [Fact]
        public void ErrorResponse_Timestamp_ShouldBeSetToCurrentTime()
        {
            // Arrange
            DateTime beforeCreation = DateTime.UtcNow;

            // Act
            ErrorResponse errorResponse = ErrorResponse.Create("Test", 500);
            DateTime afterCreation = DateTime.UtcNow;

            // Assert
            Assert.True(errorResponse.Timestamp >= beforeCreation);
            Assert.True(errorResponse.Timestamp <= afterCreation);
        }

        #endregion
    }
}