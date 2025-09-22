using JokeMachine.Api.Models;

namespace JokeMachine.Api.Services
{
    public interface IJokeService
    {
        Task<JokeResponse> GetRandomJokeAsync();
        Task<JokeResponse> GetJokeFromOfficialApiAsync();
        Task<JokeResponse> GetJokeFromDadJokeApiAsync();
    }
}