using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Queries;
using System.Net;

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
            var result = await _mediator.Send(new GetPersonByNameQuery()
            {
                Name = name
            });

            return Ok(result);         
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateDuty(string name, [FromBody] CreateDutyRequest request)
        {
            var result = await _mediator.Send(new CreateAstronautDuty()
            {
                Name = name,
                Rank = request.Rank,
                DutyTitle = request.DutyTitle,
                DutyStartDate = request.DutyStartDate
            });
            return Ok(result);           
        }
        public record CreateDutyRequest(string Rank, string DutyTitle, DateTime DutyStartDate);
    }
}