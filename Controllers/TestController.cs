using Microsoft.AspNetCore.Mvc;

namespace dz24.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Hello World");
        }

        [HttpGet("slow")]
        public async Task<IActionResult> GetSlow()
        {
            await Task.Delay(600);
            return Ok("Запрос выполняется дольше 500 мс");
        }
    }
}