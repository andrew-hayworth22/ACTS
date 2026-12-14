using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Queries;
using StargateAPI.Contracts;

namespace StargateAPI.Controllers
{
   
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/people")]
    public class PeopleController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PeopleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("")]
        public async Task<IActionResult> GetPeople()
        {
            var result = await _mediator.Send(new GetPeopleQuery(){});

            return Ok(result);
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetPersonByName(string name)
        {
            var result = await _mediator.Send(new GetPersonByNameQuery()
            {
                Name = name
            });

            return Ok(result);
        }

        [HttpPost("")]
        public async Task<IActionResult> CreatePerson([FromBody] CreatePersonRequest request)
        {
            var result = await _mediator.Send(new CreatePersonCommand()
            {
                Name = request.Name
            });

            return Ok(result);
        }
    }
}