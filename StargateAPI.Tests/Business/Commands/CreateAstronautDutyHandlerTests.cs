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
    public class CreateAstronautDutyHandlerTests : IDisposable
    {
        private readonly TestDb _db = new();

        public void Dispose()
        {
            _db.Dispose();
        }

        private static AstronautDuty Duty(string title, DateTime start, DateTime? end = null, string rank = "1LT") =>
            new() { Rank = rank, Title = title, StartDate = start, EndDate = end };

        private async Task SeedPersonAsync(string name, params AstronautDuty[] duties)
        {
            var person = new Person { Name = name };
            foreach (var duty in duties)
                person.AstronautDuties.Add(duty);

            _db.Context.People.Add(person);
            await _db.Context.SaveChangesAsync();
        }

        private async Task<CreateAstronautDutyResult> HandleAsync(string name, string title, DateTime start, string rank = "1LT")
        {
            var handler = new CreateAstronautDutyHandler(_db.Context);
            var command = new CreateAstronautDutyCommand { Name = name, Rank = rank, DutyTitle = title, DutyStartDate = start };
            return await handler.Handle(command, CancellationToken.None);
        }

        private async Task<List<AstronautDuty>> GetDutiesAsync(string name) =>
            await _db.Context.AstronautDuties
                .Where(d => d.Person.Name == name)
                .OrderBy(d => d.StartDate)
                .ToListAsync();

        [Fact]
        public async Task Handle_UnknownPerson_ThrowsNotFound()
        {
            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() =>
                HandleAsync("Nobody", "Pilot", new DateTime(2020, 1, 1)));
        }

        [Fact]
        public async Task Handle_NameDifferentCase_AddsDuty()
        {
            // Arrange
            await SeedPersonAsync("Jane Doe");

            // Act
            await HandleAsync("jane doe", "Pilot", new DateTime(2020, 1, 1));

            // Assert
            Assert.Single(await GetDutiesAsync("Jane Doe"));
        }

        [Fact]
        public async Task Handle_FirstDuty_SavesOpenDuty()
        {
            // Arrange
            await SeedPersonAsync("Jane Doe");

            // Act
            var result = await HandleAsync("Jane Doe", "Pilot", new DateTime(2020, 1, 1), rank: "2LT");

            // Assert
            var duty = Assert.Single(await GetDutiesAsync("Jane Doe"));
            Assert.Equal(result.Id, duty.Id);
            Assert.Equal("2LT", duty.Rank);
            Assert.Equal("Pilot", duty.Title);
            Assert.Equal(new DateTime(2020, 1, 1), duty.StartDate);
            Assert.Null(duty.EndDate);
        }

        [Fact]
        public async Task Handle_FirstDutyIsRetired_ThrowsValidation()
        {
            await SeedPersonAsync("Jane Doe");

            await Assert.ThrowsAsync<ValidationException>(() =>
                HandleAsync("Jane Doe", "RETIRED", new DateTime(2020, 1, 1)));

            Assert.Empty(await GetDutiesAsync("Jane Doe"));
        }

        [Fact]
        public async Task Handle_LaterDuty_ClosesPreviousDutyDayBefore()
        {
            await SeedPersonAsync("Jane Doe",
                Duty("Pilot", new DateTime(2018, 1, 1), new DateTime(2019, 12, 31)),
                Duty("Engineer", new DateTime(2020, 1, 1)));

            await HandleAsync("Jane Doe", "Commander", new DateTime(2022, 6, 1));

            var duties = await GetDutiesAsync("Jane Doe");
            Assert.Equal(new DateTime(2019, 12, 31), duties[0].EndDate);
            Assert.Equal(new DateTime(2022, 5, 31), duties[1].EndDate);
            Assert.Null(duties[2].EndDate);
        }

        [Fact]
        public async Task Handle_PersonIsRetired_ThrowsValidation()
        {
            await SeedPersonAsync("Jane Doe",
                Duty("Pilot", new DateTime(2020, 1, 1), new DateTime(2022, 12, 31)),
                Duty("RETIRED", new DateTime(2023, 1, 1)));

            await Assert.ThrowsAsync<ValidationException>(() =>
                HandleAsync("Jane Doe", "Commander", new DateTime(2024, 1, 1)));

            Assert.Equal(2, (await GetDutiesAsync("Jane Doe")).Count);
        }

        [Fact]
        public async Task Handle_IdenticalDuty_ReturnsExistingId()
        {
            await SeedPersonAsync("Jane Doe");
            var first = await HandleAsync("Jane Doe", "Pilot", new DateTime(2020, 1, 1));

            var second = await HandleAsync("Jane Doe", "Pilot", new DateTime(2020, 1, 1));

            Assert.Equal(first.Id, second.Id);
            Assert.Single(await GetDutiesAsync("Jane Doe"));
        }

        [Fact]
        public async Task Handle_SameStartDateDifferentDuty_ThrowsConflict()
        {
            await SeedPersonAsync("Jane Doe", Duty("Pilot", new DateTime(2020, 1, 1)));

            await Assert.ThrowsAsync<ConflictException>(() =>
                HandleAsync("Jane Doe", "Commander", new DateTime(2020, 1, 1)));
        }

        [Fact]
        public async Task Handle_DateBetweenExistingDuties_ThrowsConflict()
        {
            await SeedPersonAsync("Jane Doe",
                Duty("Pilot", new DateTime(2018, 1, 1), new DateTime(2019, 12, 31)),
                Duty("Commander", new DateTime(2020, 1, 1)));

            await Assert.ThrowsAsync<ConflictException>(() =>
                HandleAsync("Jane Doe", "Engineer", new DateTime(2019, 6, 1)));

            Assert.Equal(2, (await GetDutiesAsync("Jane Doe")).Count);
        }

        [Fact]
        public async Task Handle_BeforeFirstDuty_BackfillsEndingDayBeforeFirst()
        {
            await SeedPersonAsync("Jane Doe", Duty("Commander", new DateTime(2020, 1, 1)));

            await HandleAsync("Jane Doe", "Pilot", new DateTime(2018, 1, 1));

            var duties = await GetDutiesAsync("Jane Doe");
            Assert.Equal(new DateTime(2018, 1, 1), duties[0].StartDate);
            Assert.Equal(new DateTime(2019, 12, 31), duties[0].EndDate);
            Assert.Null(duties[1].EndDate);
        }

        [Fact]
        public async Task Handle_BackfilledRetirement_ThrowsValidation()
        {
            await SeedPersonAsync("Jane Doe", Duty("Commander", new DateTime(2020, 1, 1)));

            await Assert.ThrowsAsync<ValidationException>(() =>
                HandleAsync("Jane Doe", "RETIRED", new DateTime(2018, 1, 1)));
        }

    }
}