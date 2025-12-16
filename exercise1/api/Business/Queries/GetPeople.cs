using Dapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Business.Dtos;
using StargateAPI.Controllers;

namespace StargateAPI.Business.Queries
{
    public class GetPeople : IRequest<GetPeopleResult>
    {

    }

    public class GetPeopleHandler : IRequestHandler<GetPeople, GetPeopleResult>
    {
        public readonly StargateContext _context;
        public GetPeopleHandler(StargateContext context)
        {
            _context = context;
        }
        public async Task<GetPeopleResult> Handle(GetPeople request, CancellationToken cancellationToken)
        {
            var people = await _context.People
                .AsNoTracking()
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
                .ToListAsync(cancellationToken);

            return new GetPeopleResult { People = people };
        }
    }

    public class GetPeopleResult : BaseResponse
    {
        public List<PersonAstronaut> People { get; set; } = new List<PersonAstronaut> { };

    }
}
