using MediatR;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Business.Dtos;

namespace StargateAPI.Business.Queries
{
    public class GetPeopleQuery : IRequest<GetPeopleResult>
    {

    }

    public class GetPeopleHandler : IRequestHandler<GetPeopleQuery, GetPeopleResult>
    {
        public readonly StargateContext _context;
        public GetPeopleHandler(StargateContext context)
        {
            _context = context;
        }
        public async Task<GetPeopleResult> Handle(GetPeopleQuery request, CancellationToken cancellationToken)
        {
            var people = await _context.People
                .AsNoTracking()
                .Include(p => p.AstronautDuties)
                .OrderBy(p => p.Name)
                .ToListAsync(cancellationToken);


            return new GetPeopleResult
            {
                People = people.Select(PersonAstronautDTO.From).ToList()
            };
        }
    }

    public class GetPeopleResult
    {
        public List<PersonAstronautDTO> People { get; set; } = new List<PersonAstronautDTO> { };
    }
}
