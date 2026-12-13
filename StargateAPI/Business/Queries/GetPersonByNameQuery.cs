using Dapper;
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
            /* Original Dapper code vulnerable to SQL injection, replaced with EF query */

            /*
            var result = new GetPersonByNameResult();
            
            var query = $"SELECT a.Id as PersonId, a.Name, b.CurrentRank, b.CurrentDutyTitle, b.CareerStartDate, b.CareerEndDate FROM [Person] a LEFT JOIN [AstronautDetail] b on b.PersonId = a.Id WHERE '{request.Name}' = a.Name";

            var person = await _context.Connection.QueryAsync<PersonAstronaut>(query);
            */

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
