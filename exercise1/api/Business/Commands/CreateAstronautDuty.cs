using MediatR;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Controllers;

namespace StargateAPI.Business.Commands
{
    public class CreateAstronautDuty : IRequest<CreateAstronautDutyResult>
    {
        public required string Name { get; set; }
        public required string Rank { get; set; }
        public required string DutyTitle { get; set; }
        public DateTime DutyStartDate { get; set; }
    }

    public class CreateAstronautDutyHandler : IRequestHandler<CreateAstronautDuty, CreateAstronautDutyResult>
    {
        private readonly StargateContext _context;

        public CreateAstronautDutyHandler(StargateContext context)
        {
            _context = context;
        }

        public async Task<CreateAstronautDutyResult> Handle(CreateAstronautDuty request, CancellationToken ct)
        {
            var startDate = request.DutyStartDate.Date;
            var isRetired = string.Equals(request.DutyTitle, "RETIRED", StringComparison.OrdinalIgnoreCase);

            await using var tx = await _context.Database.BeginTransactionAsync(ct);
            
            var person = await _context.People
                .SingleOrDefaultAsync(p => p.NameNormalized == request.Name.Trim().ToUpperInvariant(), ct);

            if (person is null)
                throw new PersonNotFoundException(request.Name);

            var dup = await _context.AstronautDuties
                .AsNoTracking()
                .AnyAsync(d =>
                    d.PersonId == person.Id &&
                    d.DutyTitle == request.DutyTitle &&
                    d.DutyStartDate == startDate, ct);

            if (dup)
                throw new DuplicateDutyException(request.DutyTitle);
            
            var currentDuty = await _context.AstronautDuties
                .SingleOrDefaultAsync(d => d.PersonId == person.Id && d.DutyEndDate == null, ct);

            if (currentDuty is not null)
            {
                if (startDate <= currentDuty.DutyStartDate.Date)
                    throw new InvalidStartDateException(startDate,  currentDuty.DutyStartDate);
                    
                currentDuty.DutyEndDate = startDate.AddDays(-1);
            }
            
            var detail = await _context.AstronautDetails
                .SingleOrDefaultAsync(a => a.PersonId == person.Id, ct);

            if (detail is null)
            {
                detail = new AstronautDetail
                {
                    PersonId = person.Id,
                    CareerStartDate = startDate
                };
                _context.AstronautDetails.Add(detail);
            }

            detail.CurrentDutyTitle = request.DutyTitle;
            detail.CurrentRank = request.Rank;
            
            if (isRetired)
                detail.CareerEndDate = startDate.AddDays(-1);

            var newDuty = new AstronautDuty
            {
                PersonId = person.Id,
                Rank = request.Rank,
                DutyTitle = request.DutyTitle,
                DutyStartDate = startDate,
                DutyEndDate = null
            };

            _context.AstronautDuties.Add(newDuty);

            await _context.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            return new CreateAstronautDutyResult { Id = newDuty.Id };
        }
    }

    public class CreateAstronautDutyResult : BaseResponse
    {
        public int? Id { get; set; }
    }
    
    public sealed class DuplicateDutyException : Exception
    {
        public DuplicateDutyException(string title)
            : base($"Duty '{title}' already exists.") { }
    }
    
    public sealed class PersonNotFoundException : Exception
    {
        public PersonNotFoundException(string name)
            : base($"Person '{name}' not found.") { }
    }
    
    public sealed class InvalidStartDateException : Exception
    {
        public InvalidStartDateException(DateTime startDate, DateTime currentStartDate)
            : base($"New duty start date {startDate:yyyy-MM-dd} must be after current duty start date {currentStartDate:yyyy-MM-dd}.") { }
    }
}