using Dapper;
using MediatR;
using MediatR.Pipeline;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Business.Domain;
using StargateAPI.Business.Exceptions;

namespace StargateAPI.Business.Commands
{
    public class CreateAstronautDuty : IRequest<CreateAstronautDutyResult>
    {
        public required string Name { get; set; }

        public required string Rank { get; set; }

        public required string DutyTitle { get; set; }

        public DateTime DutyStartDate { get; set; }
    }

    public class CreateAstronautDutyPreProcessor : IRequestPreProcessor<CreateAstronautDuty>
    {
        private readonly StargateContext _context;

        public CreateAstronautDutyPreProcessor(StargateContext context)
        {
            _context = context;
        }

        public Task Process(CreateAstronautDuty request, CancellationToken cancellationToken)
        {
            var person = _context.People.AsNoTracking().FirstOrDefault(z => z.Name == request.Name);

            if (person is null) throw new BadHttpRequestException("Bad Request");

            var verifyNoPreviousDuty = _context.AstronautDuties.FirstOrDefault(z => z.Title == request.DutyTitle && z.StartDate == request.DutyStartDate);

            if (verifyNoPreviousDuty is not null) throw new BadHttpRequestException("Bad Request");

            return Task.CompletedTask;
        }
    }

    public class CreateAstronautDutyHandler : IRequestHandler<CreateAstronautDuty, CreateAstronautDutyResult>
    {
        private readonly StargateContext _context;

        public CreateAstronautDutyHandler(StargateContext context)
        {
            _context = context;
        }
        public async Task<CreateAstronautDutyResult> Handle(CreateAstronautDuty request, CancellationToken cancellationToken)
        {
            var person = await _context.People
                .Include(p => p.AstronautDuties)
                .FirstOrDefaultAsync(p => p.Name == request.Name, cancellationToken);

            if (person is null)
            {
                throw new NotFoundException($"Person with name '{request.Name}' not found.");
            }

            var duties = person.AstronautDuties.OrderBy(d => d.StartDate).ToList();

            // Assumption: idempotent operation: if the same duty is already assigned, return the existing duty's ID.
            var startDate = request.DutyStartDate.Date;
            var duplicate = duties.FirstOrDefault(d =>
                d.StartDate.Date == startDate &&
                d.Rank == request.Rank &&
                d.Title == request.DutyTitle
            );
            if (duplicate is not null)
            {
                return new CreateAstronautDutyResult {
                    Id = duplicate.Id
                };
            }

            // Assumption: you cannot assign a duty to a retired astronaut.
            if (duties.Any(d => AstronautCareer.IsRetiredTitle(d.Title)))
            {
                throw new InvalidOperationException($"{person.Name}' is retired; no further duties can be assigned.");
            }

            var isRetiring = AstronautCareer.IsRetiredTitle(request.DutyTitle);
            DateTime? endDate = null;
            if (duties.Count == 0)
            {
                // Assumption: the first duty assigned to a person cannot be retirement.
                if (isRetiring)
                {
                    throw new ValidationException("A person's first duty cannot be retirement.");
                }
                
            }
            else if (startDate > duties[^-1].StartDate)
            {
                duties[^-1].EndDate = startDate.AddDays(-1);
            }
            // Assumption: you can only backfill before the first duty.
            else if (startDate < duties[0].StartDate)
            {
                if (isRetiring)
                {
                    throw new ValidationException("Retirement must be a person's last duty.");
                }

                endDate = duties[0].StartDate.AddDays(-1);
            }
            else
            {
                throw new ConflictException($"A duty starting {startDate:yyyy-MM-dd} overlaps '{person.Name}''s existing duties.");
            }

            var duty = new AstronautDuty
            {
                PersonId = person.Id,
                Rank = request.Rank,
                Title = request.DutyTitle,
                StartDate = startDate,
                EndDate = endDate,
            };

            _context.AstronautDuties.Add(duty);
            await _context.SaveChangesAsync(cancellationToken);

            return new CreateAstronautDutyResult
            {
                Id = duty.Id
            };
        }
    }

    public class CreateAstronautDutyResult
    {
        public int? Id { get; set; }
    }
}
