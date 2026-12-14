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
    [Route("api/v{version:apiVersion}/people/{name}/duties")]
    public class DutiesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public DutiesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("")]
        public async Task<IActionResult> GetDutiesByName(string name)
        {
            var result = await _mediator.Send(new GetDutiesByNameQuery()
            {
                Name = name
            });

            return Ok(result);         
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateDuty(string name, [FromBody] CreateDutyRequest request)
        {
            var result = await _mediator.Send(new CreateAstronautDutyCommand()
            {
                Name = name,
                Rank = request.Rank,
                DutyTitle = request.DutyTitle,
                DutyStartDate = request.DutyStartDate!.Value
            });
            return Ok(result);           
        }
    }
}