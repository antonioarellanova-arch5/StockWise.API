using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockWise.Application.Features.Users.Commands;

namespace StockWise.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator) => _mediator = mediator;

        [HttpPost("login")]
        public async Task<ActionResult<string>> Login([FromBody] LoginRequest request) 
        {
            var token = await _mediator.Send(request);
            return Ok(new { Token = token });
        }

        [HttpPost("register")]
        public async Task<ActionResult<bool>> Register(RegisterRequest request)
        {
            return Ok(await _mediator.Send(request));
        }
    }


}

