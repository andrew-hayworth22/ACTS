using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Data;
using StargateAPI.Business.Exceptions;
using StargateAPI.Tests.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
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
            var command = new CreatePersonCommand { Name = "John Doe" };

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotEqual(0, result.Id);
            var savedPerson = await _db.Context.People.SingleAsync();
            Assert.Equal(command.Name, savedPerson.Name);
        }

        [Fact]
        public async Task Handle_SameName_ThrowsConflict()
        {
            // Arrange
            var handler = new CreatePersonHandler(_db.Context);
            _db.Context.People.Add(new Person { Name = "John Doe" });
            await _db.Context.SaveChangesAsync();
            var command = new CreatePersonCommand { Name = "John Doe" };

            // Act & Assert
            await Assert.ThrowsAsync<ConflictException>(() => handler.Handle(command, CancellationToken.None));
            var people = await _db.Context.People.AsNoTracking().Where(p => p.Name == command.Name).ToListAsync();
            Assert.Single(people);
        }
    }
}