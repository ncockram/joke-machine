using Microsoft.AspNetCore.Mvc;
using JokeMachine.Api.Models;
using JokeMachine.Api.Services;

namespace JokeMachine.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JokesController : ControllerBase
    {
        private readonly IJokeService _jokeService;
        private readonly ILogger<JokesController> _logger;

        public JokesController(IJokeService jokeService, ILogger<JokesController> logger)
        {
            _jokeService = jokeService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<JokeResponse>> GetRandomJoke([FromQuery] bool simulateError = false)
        {
            if (simulateError)
            {
                _logger.LogWarning("Simulating error as requested");
                return StatusCode(503, ErrorResponse.Create("Simulated API error", 503, "This error was simulated for testing purposes"));
            }

            try
            {
                JokeResponse result = await _jokeService.GetRandomJokeAsync();

                if (result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    _logger.LogError("Failed to get joke: {Error}", result.Error);
                    return StatusCode(503, ErrorResponse.Create(result.Error ?? "Unknown error", 503));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetRandomJoke");
                return StatusCode(500, ErrorResponse.Create("Internal server error", 500, ex.Message));
            }
        }

        [HttpGet("official")]
        public async Task<ActionResult<JokeResponse>> GetOfficialJoke()
        {
            try
            {
                JokeResponse result = await _jokeService.GetJokeFromOfficialApiAsync();
                return result.Success ? Ok(result) : StatusCode(503, ErrorResponse.Create(result.Error ?? "Unknown error", 503));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting official joke");
                return StatusCode(500, ErrorResponse.Create("Internal server error", 500, ex.Message));
            }
        }

        [HttpGet("dad")]
        public async Task<ActionResult<JokeResponse>> GetDadJoke()
        {
            try
            {
                JokeResponse result = await _jokeService.GetJokeFromDadJokeApiAsync();
                return result.Success ? Ok(result) : StatusCode(503, ErrorResponse.Create(result.Error ?? "Unknown error", 503));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dad joke");
                return StatusCode(500, ErrorResponse.Create("Internal server error", 500, ex.Message));
            }
        }
    }
}