using MediatR;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Business.Exceptions;

namespace StargateAPI.Business.Commands
{
    public class CreatePersonCommand : IRequest<CreatePersonResult>
    {
        public required string Name { get; set; } = string.Empty;
    }

    public class CreatePersonHandler : IRequestHandler<CreatePersonCommand, CreatePersonResult>
    {
        private readonly StargateContext _context;

        public CreatePersonHandler(StargateContext context)
        {
            _context = context;
        }
        public async Task<CreatePersonResult> Handle(CreatePersonCommand request, CancellationToken cancellationToken)
        {
            var exists = await _context.People
                .AnyAsync(p => p.Name == request.Name, cancellationToken);

            if (exists)
                throw new ConflictException($"A person named '{request.Name}' already exists.");

            var person = new Person()
            {
                Name = request.Name
            };

            _context.People.Add(person);

            await _context.SaveChangesAsync();

            return new CreatePersonResult()
            {
                Id = person.Id
            };
          
        }
    }

    public class CreatePersonResult
    {
        public int Id { get; set; }
    }
}
