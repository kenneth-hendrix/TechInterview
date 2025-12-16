using MediatR;
using Microsoft.AspNetCore.Mvc;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Queries;
using System.Net;

namespace StargateAPI.Controllers
{
   
    [ApiController]
    [Route("[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PersonController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("")]
        public async Task<IActionResult> GetPeople(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetPeople(), ct);
            return this.GetResponse(result);
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetPersonByName(string name, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetPersonByName { Name = name }, ct);
            return this.GetResponse(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePerson([FromQuery] string name, CancellationToken ct)
        {
            var result = await _mediator.Send(new CreatePerson { Name = name }, ct);
            return this.GetResponse(result);
        }
    }
}