using StargateAPI.Business.Data;
using StargateAPI.Business.Queries;
using StargateAPI.Tests.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StargateAPI.Tests.Business.Queries
{
    public class GetPeopleQueryHandlerTests: IDisposable
    {
        private readonly TestDb _db = new();

        public void Dispose()
        {
            _db.Dispose();
        }

        private async Task SeedAsync(params Person[] people)
        {
            _db.Context.People.AddRange(people);
            await _db.Context.SaveChangesAsync();
        }

        private async Task<GetPeopleResult> HandleAsync()
        {
            var handler = new GetPeopleHandler(_db.Context);
            return await handler.Handle(new GetPeopleQuery(), CancellationToken.None);
        }

        [Fact]
        public async Task Handle_NoPeople_ReturnsNone()
        {
            // Act
            var result = await HandleAsync();

            // Assert
            Assert.Empty(result.People);
        }

        [Fact]
        public async Task Handle_MultiplePeople_ReturnsAll()
        {
            // Arrange
            await SeedAsync(
                new Person { Name = "charlie" },
                new Person { Name = "Bob" },
                new Person { Name = "alice" });

            // Act
            var result = await HandleAsync();

            // Assert
            Assert.Equal(new[] { "alice", "Bob", "charlie" }, result.People.Select(p => p.Name));
        }

        [Fact]
        public async Task Handle_PersonWithoutDuties_HasEmptyCareer()
        {
            // Arrange
            await SeedAsync(new Person { Name = "John Doe" });

            // Act
            var result = await HandleAsync();

            // Assert
            var person = Assert.Single(result.People);
            Assert.Equal(string.Empty, person.CurrentRank);
            Assert.Equal(string.Empty, person.CurrentDutyTitle);
            Assert.Null(person.CareerStartDate);
            Assert.Null(person.CareerEndDate);
        }

        [Fact]
        public async Task Handle_PersonWithDuties_ReturnsCareerFromDuties()
        {
            // Arrange
            await SeedAsync(new Person
            {
                Name = "Jane Doe",
                AstronautDuties =
                {
                    new AstronautDuty { Rank = "2LT", Title = "Pilot", StartDate = new DateTime(2020, 1, 1), EndDate = new DateTime(2022, 5, 31) },
                    new AstronautDuty { Rank = "1LT", Title = "Commander", StartDate = new DateTime(2022, 6, 1) },
                },
            });

            // Act
            var result = await HandleAsync();

            // Assert
            var person = Assert.Single(result.People);
            Assert.Equal("1LT", person.CurrentRank);
            Assert.Equal("Commander", person.CurrentDutyTitle);
            Assert.Equal(new DateTime(2020, 1, 1), person.CareerStartDate);
            Assert.Null(person.CareerEndDate);
        }
    }
}
