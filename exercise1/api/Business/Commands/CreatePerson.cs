using MediatR;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Controllers;
using Microsoft.Data.Sqlite;

namespace StargateAPI.Business.Commands
{
    public class CreatePerson : IRequest<CreatePersonResult>
    {
        public required string Name { get; set; } = string.Empty;
    }

    public class CreatePersonHandler : IRequestHandler<CreatePerson, CreatePersonResult>
    {
        private readonly StargateContext _context;

        public CreatePersonHandler(StargateContext context)
        {
            _context = context;
        }
        public async Task<CreatePersonResult> Handle(CreatePerson request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException("Name is required.");

            var newPerson = new Person { 
                Name = request.Name.Trim(), 
                NameNormalized =  request.Name.Trim().ToUpperInvariant() 
            };

            _context.People.Add(newPerson);

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqliteException sqliteEx && sqliteEx.SqliteErrorCode == 19)
            {
                throw new DuplicatePersonException(request.Name);
            }

            return new CreatePersonResult{ Id = newPerson.Id};
        }
    }

    public class CreatePersonResult : BaseResponse
    {
        public int Id { get; set; }
    }

    public sealed class DuplicatePersonException : Exception
    {
        public DuplicatePersonException(string name)
            : base($"Person '{name}' already exists.") { }
    }
}
