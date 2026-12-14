# StargateAPI Notes

## Assumptions

### Breaking changes are allowed

I treated this as a pre-production system, so I changed the API contract and regenerated the initial migration rather than layering changes on top of it.

If this were live in production, I would instead:
- Keep the original endpoints working and ship the new design as a new API version.
- Leave the initial migration untouched and add new migrations for each schema change.

### AI Tooling

I used Claude as a pair programmer throughout to refresh myself on .NET and EF idioms quickly and to talk through design options.
I typed and reviewed the code myself, and the decisions are mine.
In a production environment, I would ensure that the tooling meets our security expectations and that no confidential data is given to the LLM.

### Business logic assumptions

#### 1. Operations should be idempotent for identical requests

Assuming this service will be used by the third party mentioned in the README, we should gracefully handle retries/replays.

#### 2. Retired astronauts can no longer be assigned duties

Once a person is retired, they cannot be assigned any further duties.
This is enforced by checking the person's existing duties for a retired title before allowing a new duty to be assigned.

#### 3. The first duty assigned to a person cannot be retirement

Retirement being the first duty resulted in a career end date one day before the start date, breaking our business rules.

#### 4. You can only backfill before the first duty

Backfilling a duty between two existing duties would require adjusting the end date of the previous duty, which could lead to unwanted data manipulation.

## Improvements

### Schema Normalization

The original schema's AstronautDetail table was entirely derived from an astronaut's duties.
Keeping this table in sync with the duties created potential for drift/staleness, so I removed it and replaced it with a computed property on the Person entity (AstronautCareer).

A person's duty list is now the source of truth with the career being computed by one function (AstronautCareer.From) that takes the duty list as input and returns the career details.

The API contract remains the same, with people's astronaut details being returned in the PersonAstronautDTO, but the details are now computed on the fly rather than being stored in a separate table.

While this does cost a bit more on reads, it saves a bit on writes, simplifies the codebase, and eliminates the risk of data drift/staleness.

### REST Design Update

The original API design was not following best practices, so I updated the design to follow best practices.

| Original Endpoint | New Endpoint |
|-|-|
| GET /Person | GET /api/v1/people |
| GET /Person/{name} | GET /api/v1/people/{name} |
| POST /Person | POST /api/v1/people |
| GET /AstronautDuty/{name} | GET /api/v1/people/\{name\}/duties/ |
| POST /AstronautDuty/{name} | POST /api/v1/people/\{name\}/duties/ |

Duties are now modeled as a sub-resource of people.
The API is now prefixed with /api/v1 to allow for future versions of the API to be released without breaking existing clients.

### Error handling

The original code returned 200 OK with `Success = false`, or a generic 400. Now:
- Handlers throw defined business exceptions.
- A global exception handler maps them to their respective HTTP code.
- Errors are logged with one structured message template.

###	Logging

Logging is implemented as a MediatR pipeline behavior:
- Each request writes a row to the `Log` table.
- Expected outcomes (not found, conflict, validation) are logged as warnings; unexpected exceptions as errors, including the stack trace.
- The exception is rethrown, so the global exception handler still produces the response.

### EF standardization

The original queries and commands built SQL with string interpolation, which allowed SQL injection.
These were replaced with EF Core LINQ queries, which are parameterized.
I could have kept Dapper for reads and EF for writes, but standardized on EF for simplicity.

### Testing

Added the `StargateAPI.Tests` xUnit project complete with tests for the handlers and the API endpoints.

### Angular Frontend

An Angular application with people list and detail screens lives at StargateUI.