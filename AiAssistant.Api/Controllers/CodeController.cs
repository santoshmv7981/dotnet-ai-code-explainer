using AiAssistant.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AiAssistant.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CodeController : ControllerBase
    {
        private readonly IAIService _aiService;

        public CodeController(IAIService aiService)
        {
            _aiService = aiService;
        }

        public class CodeRequest
        {
            public string Code { get; set; } = string.Empty;
            public string Language { get; set; } = "csharp";
        }

        [HttpPost("explain")]
        public async Task<IActionResult> Explain([FromBody] CodeRequest request)
        {
            var explanation = await _aiService.ExplainCodeAsync(request.Code, request.Language);

            return Ok(new { explanation });
        }
    }
}
