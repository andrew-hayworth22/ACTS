# StargateAPI Notes

## Assumptions

### Breaking Changes

I made the assumption that breaking changes were allowed, as the original design of the API did not follow best practices.

If this was a live API in production, I would have made the changes in a new version of the API, and left the original API intact.

I also would not have made the changes to the initial database migration, as this would have broken any existing deployments.

Instead, I would have created new migration(s) to update the database schema.

## Highlights

### REST Design Update

The original API design was not following best practices, so I updated the design to follow best practices.

#### Original REST Design

GET /Person
GET /Person/{name}
POST /Person

GET /AstronautDuty
GET /AstronautDuty/{name}

#### Updated REST Design

I added API versioning to the API via the Asp.Versioning.Mvc.ApiExplorer package, and updated the REST design to follow best practices.

GET /

### Testing

Added StargateAPI.Tests project for unit testing.

### EF Standardization

Standardized on EF across codebase, fixing SQL injection issues along the way.
Could have split use of EF and Dapper across query and command handlers, but decided to standardize on EF for simplicity.

