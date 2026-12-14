using MediatR;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Business.Dtos;
using StargateAPI.Business.Exceptions;

namespace StargateAPI.Business.Queries
{
    public class GetDutiesByNameQuery : IRequest<GetDutiesByNameResult>
    {
        public string Name { get; set; } = string.Empty;
    }

    public class GetDutiesByNameHandler : IRequestHandler<GetDutiesByNameQuery, GetDutiesByNameResult>
    {
        private readonly StargateContext _context;

        public GetDutiesByNameHandler(StargateContext context)
        {
            _context = context;
        }

        public async Task<GetDutiesByNameResult> Handle(GetDutiesByNameQuery request, CancellationToken cancellationToken)
        {
            var person = await _context.People
                .AsNoTracking()
                .Include(p => p.AstronautDuties.OrderByDescending(d => d.StartDate))
                .FirstOrDefaultAsync(p => p.Name == request.Name, cancellationToken);
            
            if (person is null)
            {
                throw new NotFoundException($"Person with name '{request.Name}' not found.");
            }

            return new GetDutiesByNameResult
            {
                Person = PersonAstronautDTO.From(person),
                AstronautDuties = person.AstronautDuties
                    .OrderByDescending(d => d.StartDate)
                    .Select(AstronautDutyDTO.From)
                    .ToList(),
            };
        }
    }

    public class GetDutiesByNameResult
    {
        public PersonAstronautDTO Person { get; set; } = null!;
        public List<AstronautDutyDTO> AstronautDuties { get; set; } = [];
    }
}
