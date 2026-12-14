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
    public class GetPersonByNameHandlerTests : IDisposable
    {
        private readonly TestDb _db = new();

        public void Dispose()
        {
            _db.Dispose();
        }

        [Fact]
        public async Task Handle_ExistingName_ReturnsPerson()
        {
            // Arrange
            var handler = new GetPersonByNameHandler(_db.Context);
            var person1 = new Person { Name = "John Doe" };
            var person2 = new Person { Name = "Jane Doe" };
            _db.Context.People.AddRange(person1, person2);
            await _db.Context.SaveChangesAsync();
            var query = new GetPersonByNameQuery { Name = "Jane Doe" };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            var fetchedPerson = _db.Context.People.FirstOrDefault(p => p.Name == "Jane Doe");
            Assert.NotNull(result?.Person);
            Assert.Equal(person2.Name, result.Person.Name);
            Assert.Equal(fetchedPerson?.Id, result.Person.PersonId);
        }

        [Fact]
        public async Task Handle_NameWithApostrophe_ReturnsPerson()
        {
            // Arrange
            var handler = new GetPersonByNameHandler(_db.Context);
            var person = new Person { Name = "Jason O'Connor" };
            _db.Context.People.Add(person);
            await _db.Context.SaveChangesAsync();
            var query = new GetPersonByNameQuery { Name = "Jason O'Connor" };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(result?.Person);
            Assert.Equal(person.Name, result.Person.Name);
        }

        [Fact]
        public async Task Handle_DifferentCase_ReturnsPerson()
        {
            // Arrange
            var handler = new GetPersonByNameHandler(_db.Context);
            var person = new Person { Name = "John Doe" };
            _db.Context.People.Add(person);
            await _db.Context.SaveChangesAsync();
            var query = new GetPersonByNameQuery { Name = "john doe" };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(result?.Person);
            Assert.Equal(person.Name, result.Person.Name);
        }

        [Fact]
        public async Task Handle_PersonWithDuty_ReturnsCareer()
        {
            // Arrange
            var handler = new GetPersonByNameHandler(_db.Context);
            _db.Context.People.Add(new Person
            {
                Name = "Jane Doe",
                AstronautDuties =
                {
                    new AstronautDuty { Rank = "1LT", Title = "Commander", StartDate = new DateTime(2022, 6, 1) },
                },
            });
            await _db.Context.SaveChangesAsync();

            // Act
            var result = await handler.Handle(new GetPersonByNameQuery { Name = "Jane Doe" }, CancellationToken.None);

            // Assert
            Assert.Equal("1LT", result.Person!.CurrentRank);
            Assert.Equal("Commander", result.Person.CurrentDutyTitle);
            Assert.Equal(new DateTime(2022, 6, 1), result.Person.CareerStartDate);
            Assert.Null(result.Person.CareerEndDate);
        }

        [Fact]
        public async Task Handle_MissingPerson_ThrowsNotFoundException()
        {
            // Arrange
            var handler = new GetPersonByNameHandler(_db.Context);
            var query = new GetPersonByNameQuery { Name = "Non-existent Person" };

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(query, CancellationToken.None));
        }
    }
}
