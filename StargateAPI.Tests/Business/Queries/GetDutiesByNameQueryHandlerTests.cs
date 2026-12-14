using StargateAPI.Business.Data;
using StargateAPI.Business.Exceptions;
using StargateAPI.Business.Queries;
using StargateAPI.Tests.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StargateAPI.Tests.Business.Queries
{
    public class GetDutiesByNameQueryHandlerTests: IDisposable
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

        private async Task<GetDutiesByNameResult> HandleAsync(string name)
        {
            var handler = new GetDutiesByNameHandler(_db.Context);
            return await handler.Handle(new GetDutiesByNameQuery { Name = name }, CancellationToken.None);
        }

        [Fact]
        public async Task Handle_PersonWithoutDuties_ReturnsPersonAndEmptyList()
        {
            // Arrange
            await SeedAsync(new Person { Name = "John Doe" });

            // Act
            var result = await HandleAsync("John Doe");

            // Assert
            Assert.Equal("John Doe", result.Person.Name);
            Assert.Empty(result.AstronautDuties);
            Assert.Null(result.Person.CareerStartDate);
        }

        [Fact]
        public async Task Handle_PersonWithDuties_ReturnsAllDutiesMostRecentFirst()
        {
            // Arrange
            await SeedAsync(new Person
            {
                Name = "Ed White",
                AstronautDuties =
                {
                    new AstronautDuty { Rank = "1LT", Title = "Engineer", StartDate = new DateTime(2015, 1, 1), EndDate = new DateTime(2018, 12, 31) },
                    new AstronautDuty { Rank = "CPT", Title = "RETIRED", StartDate = new DateTime(2023, 1, 1) },
                    new AstronautDuty { Rank = "2LT", Title = "Pilot", StartDate = new DateTime(2010, 3, 1), EndDate = new DateTime(2014, 12, 31) },
                    new AstronautDuty { Rank = "CPT", Title = "Commander", StartDate = new DateTime(2019, 1, 1), EndDate = new DateTime(2022, 12, 31) },
                },
            });

            // Act
            var result = await HandleAsync("Ed White");

            // Assert
            Assert.Equal(
                new[] { "RETIRED", "Commander", "Engineer", "Pilot" },
                result.AstronautDuties.Select(d => d.Title));
        }

        [Fact]
        public async Task Handle_PersonWithDuties_MapsDutyFields()
        {
            // Arrange
            await SeedAsync(new Person
            {
                Name = "Jane Doe",
                AstronautDuties =
                {
                    new AstronautDuty { Rank = "2LT", Title = "Pilot", StartDate = new DateTime(2020, 1, 1), EndDate = new DateTime(2022, 5, 31) },
                },
            });

            // Act
            var result = await HandleAsync("Jane Doe");

            // Assert
            var duty = Assert.Single(result.AstronautDuties);
            Assert.NotEqual(0, duty.Id);
            Assert.Equal("2LT", duty.Rank);
            Assert.Equal("Pilot", duty.Title);
            Assert.Equal(new DateTime(2020, 1, 1), duty.StartDate);
            Assert.Equal(new DateTime(2022, 5, 31), duty.EndDate);
        }

        [Fact]
        public async Task Handle_PersonWithDuties_ReturnsCareerSummary()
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
            var result = await HandleAsync("Jane Doe");

            // Assert
            Assert.Equal("1LT", result.Person.CurrentRank);
            Assert.Equal("Commander", result.Person.CurrentDutyTitle);
            Assert.Equal(new DateTime(2020, 1, 1), result.Person.CareerStartDate);
        }

        [Fact]
        public async Task Handle_MultiplePeople_ReturnsOnlyRequestedPersonsDuties()
        {
            // Arrange
            await SeedAsync(
                new Person
                {
                    Name = "Jane Doe",
                    AstronautDuties =
                    {
                        new AstronautDuty { Rank = "1LT", Title = "Commander", StartDate = new DateTime(2022, 6, 1) },
                    },
                },
                new Person
                {
                    Name = "John Doe",
                    AstronautDuties =
                    {
                        new AstronautDuty { Rank = "2LT", Title = "Pilot", StartDate = new DateTime(2021, 1, 1) },
                    },
                });

            // Act
            var result = await HandleAsync("Jane Doe");

            // Assert
            var duty = Assert.Single(result.AstronautDuties);
            Assert.Equal("Commander", duty.Title);
        }

        [Fact]
        public async Task Handle_DifferentCase_ReturnsPerson()
        {
            // Arrange
            await SeedAsync(new Person { Name = "Jane Doe" });

            // Act
            var result = await HandleAsync("jane doe");

            // Assert
            Assert.Equal("Jane Doe", result.Person.Name);
        }

        [Fact]
        public async Task Handle_UnknownName_ThrowsNotFound()
        {
            // Act + Assert
            await Assert.ThrowsAsync<NotFoundException>(() => HandleAsync("Nobody"));
        }
    }
}
