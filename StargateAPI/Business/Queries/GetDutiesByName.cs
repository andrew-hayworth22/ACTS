using Dapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Business.Dtos;
using StargateAPI.Controllers;

namespace StargateAPI.Business.Queries
{
    public class GetDutiesByName : IRequest<GetDutiesByNameResult>
    {
        public string Name { get; set; } = string.Empty;
    }

    public class GetDutiesByNameHandler : IRequestHandler<GetDutiesByName, GetDutiesByNameResult>
    {
        private readonly StargateContext _context;

        public GetDutiesByNameHandler(StargateContext context)
        {
            _context = context;
        }

        public async Task<GetDutiesByNameResult> Handle(GetDutiesByName request, CancellationToken cancellationToken)
        {

            var result = new GetDutiesByNameResult();

            /* Original Dapper code vulnerable to SQL injection, replaced with EF query */

            /*
            var query = $"SELECT a.Id as PersonId, a.Name, b.CurrentRank, b.CurrentDutyTitle, b.CareerStartDate, b.CareerEndDate FROM [Person] a LEFT JOIN [AstronautDetail] b on b.PersonId = a.Id WHERE \'{request.Name}\' = a.Name";

            var person = await _context.Connection.QueryFirstOrDefaultAsync<PersonAstronaut>(query);
            

            result.Person = person;

            query = $"SELECT * FROM [AstronautDuty] WHERE {person.PersonId} = PersonId Order By DutyStartDate Desc";

            var duties = await _context.Connection.QueryAsync<AstronautDuty>(query);

            result.AstronautDuties = duties.ToList();
            */

            var person = await _context.People
                .AsNoTracking()
                .Include(p => p.AstronautDuties.OrderByDescending(d => d.StartDate))
                .FirstOrDefaultAsync(p => p.Name == request.Name, cancellationToken);
            
            if (person is null)
            {
                return null;
            }


            return result;

        }
    }

    public class GetDutiesByNameResult
    {
        public PersonAstronautDTO Person { get; set; }
        public List<AstronautDuty> AstronautDuties { get; set; } = new List<AstronautDuty>();
    }
}
