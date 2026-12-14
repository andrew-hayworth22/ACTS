using MediatR;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Business.Dtos;
using StargateAPI.Business.Exceptions;

namespace StargateAPI.Business.Queries
{
    public class GetPersonByNameQuery : IRequest<GetPersonByNameResult>
    {
        public required string Name { get; set; } = string.Empty;
    }

    public class GetPersonByNameHandler : IRequestHandler<GetPersonByNameQuery, GetPersonByNameResult>
    {
        private readonly StargateContext _context;
        public GetPersonByNameHandler(StargateContext context)
        {
            _context = context;
        }

        public async Task<GetPersonByNameResult> Handle(GetPersonByNameQuery request, CancellationToken cancellationToken)
        {
            var person = await _context.People
                .AsNoTracking()
                .Include(p => p.AstronautDuties)
                .FirstOrDefaultAsync(p => p.Name == request.Name, cancellationToken);
            
            if (person is null)
            {
                throw new NotFoundException($"Person with name '{request.Name}' not found.");
            }

            return new GetPersonByNameResult
            {
                Person = person is null ? null : PersonAstronautDTO.From(person)
            };
        }
    }

    public class GetPersonByNameResult
    {
        public PersonAstronautDTO? Person { get; set; }
    }
}
