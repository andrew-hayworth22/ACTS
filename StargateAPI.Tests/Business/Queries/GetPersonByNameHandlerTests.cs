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
            var person = new Person { Name = "John Doe" };
            _db.Context.People.Add(person);
            await _db.Context.SaveChangesAsync();
            var query = new GetPersonByNameQuery { Name = "John Doe" };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(result?.Person);
            Assert.Equal(person.Name, result.Person.Name);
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
    }
}
