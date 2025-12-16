using MediatR;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Business.Dtos;
using StargateAPI.Controllers;

namespace StargateAPI.Business.Queries
{
    public class GetAstronautDutiesByName : IRequest<GetAstronautDutiesByNameResult>
    {
        public string Name { get; set; } = string.Empty;
    }

    public class GetAstronautDutiesByNameHandler
        : IRequestHandler<GetAstronautDutiesByName, GetAstronautDutiesByNameResult>
    {
        private readonly StargateContext _context;

        public GetAstronautDutiesByNameHandler(StargateContext context)
        {
            _context = context;
        }

        public async Task<GetAstronautDutiesByNameResult> Handle(GetAstronautDutiesByName request, CancellationToken ct)
        {
            var personEntity = await _context.People
                .AsNoTracking()
                .Include(p => p.AstronautDetail)
                .Include(p => p.AstronautDuties)
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.NameNormalized == request.Name.Trim().ToUpperInvariant(), ct);

            if (personEntity is null)
            {
                return new GetAstronautDutiesByNameResult
                {
                    Person = null,
                    AstronautDuties = new List<DutyDto>()
                };
            }

            var personDto = new PersonAstronaut
            {
                PersonId = personEntity.Id,
                Name = personEntity.Name,
                CurrentRank = personEntity.AstronautDetail != null 
                    ? personEntity.AstronautDetail.CurrentRank 
                    :  string.Empty,
                CurrentDutyTitle = personEntity.AstronautDetail != null
                    ? personEntity.AstronautDetail.CurrentDutyTitle 
                    : string.Empty,
                CareerStartDate = personEntity.AstronautDetail?.CareerStartDate ?? default,
                CareerEndDate = personEntity.AstronautDetail?.CareerEndDate
            };

            var duties = personEntity.AstronautDuties
                .OrderByDescending(d => d.DutyStartDate)
                .Select(d => new DutyDto()
                {
                    Id = d.Id,
                    Rank = d.Rank,
                    DutyTitle = d.DutyTitle,
                    DutyStartDate = d.DutyStartDate,
                    DutyEndDate = d.DutyEndDate
                })
                .ToList();

            return new GetAstronautDutiesByNameResult
            {
                Person = personDto,
                AstronautDuties = duties
            };
        }
    }

    public class GetAstronautDutiesByNameResult : BaseResponse
    {
        public PersonAstronaut? Person { get; set; }
        public List<DutyDto> AstronautDuties { get; set; } = new();
    }
}
