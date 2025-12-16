using Dapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Business.Dtos;
using StargateAPI.Controllers;

namespace StargateAPI.Business.Queries
{
    public class GetPersonByName : IRequest<GetPersonByNameResult>
    {
        public required string Name { get; set; } = string.Empty;
    }

    public class GetPersonByNameHandler
        : IRequestHandler<GetPersonByName, GetPersonByNameResult>
    {
        private readonly StargateContext _context;

        public GetPersonByNameHandler(StargateContext context)
        {
            _context = context;
        }

        public async Task<GetPersonByNameResult> Handle(GetPersonByName request, CancellationToken ct)
        {
            var person = await _context.People
                .AsNoTracking()
                .Where(p => p.NameNormalized == request.Name.Trim().ToUpperInvariant())
                .Select(p => new PersonAstronaut
                {
                    PersonId = p.Id,
                    Name = p.Name,
                    CurrentRank = p.AstronautDetail != null
                        ? p.AstronautDetail.CurrentRank
                        : string.Empty,
                    CurrentDutyTitle = p.AstronautDetail != null
                        ? p.AstronautDetail.CurrentDutyTitle
                        : string.Empty,
                    CareerStartDate = p.AstronautDetail != null
                        ? p.AstronautDetail.CareerStartDate
                        : null,
                    CareerEndDate = p.AstronautDetail != null
                        ? p.AstronautDetail.CareerEndDate
                        : null
                })
                .FirstOrDefaultAsync(ct);

            return new GetPersonByNameResult { Person = person };
        }
    }

    public class GetPersonByNameResult : BaseResponse
    {
        public PersonAstronaut? Person { get; set; }
    }
}
