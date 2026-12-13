using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Commands;
using StargateAPI.Tests.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StargateAPI.Tests.Business.Commands
{
    public class CreatePersonHandlerTests : IDisposable
    {
        private readonly TestDb _db = new();

        public void Dispose()
        {
            _db.Dispose();
        }

        [Fact]
        public async Task Handle_NewName_SavesPerson()
        {
            // Arrange
            var handler = new CreatePersonHandler(_db.Context);
            var command = new CreatePerson { Name = "John Doe" };

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotEqual(0, result.Id);
            var savedPerson = await _db.Context.People.SingleAsync();
            Assert.Equal(command.Name, savedPerson.Name);
        }
    }
}
