using Microsoft.AspNetCore.Mvc;

namespace JokeMachine.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public ActionResult<object> GetHealth()
        {
            object healthResponse = new
            {
                status = "Healthy",
                timestamp = DateTime.UtcNow,
                version = "1.0.0",
                service = "JokeMachine.Api"
            };

            return Ok(healthResponse);
        }
    }
}