using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Producer.Services;
using Shared.Messages;

namespace Producer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SenderController : ControllerBase
    {
        private readonly IRabbitMQService _rabbitMQService;
        public SenderController(IRabbitMQService rabbitMQService)
        {
            _rabbitMQService = rabbitMQService;
        }
        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] FirstDemoMessage firstDemoMessage,string bindingKey)
        {
            try
            {
                await _rabbitMQService.Publish(firstDemoMessage, bindingKey);
                return Ok("Ok");
            }
            catch (Exception ex) 
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
