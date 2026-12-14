using StargateAPI.Business.Data;
using StargateAPI.Business.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StargateAPI.Tests.Business.Domain
{
    public class AstronautCareerTests
    {
        private static AstronautDuty Duty(string title, DateTime start, DateTime? end = null, string rank = "1LT") =>
            new() { Rank = rank, Title = title, StartDate = start, EndDate = end };

        [Fact]
        public void From_NoDuties_ReturnsEmptyCareer()
        {
            var career = AstronautCareer.From([]);

            Assert.Equal(new AstronautCareer(string.Empty, string.Empty, null, null), career);
        }

        [Fact]
        public void From_UnsortedDuties_UsesOpenDutyAndEarliestStart()
        {
            var duties = new[]
            {
                Duty("Commander", new DateTime(2022, 6, 1), rank: "CPT"),
                Duty("Pilot", new DateTime(2020, 1, 1), new DateTime(2022, 5, 31)),
            };

            var career = AstronautCareer.From(duties);

            Assert.Equal(new AstronautCareer("CPT", "Commander", new DateTime(2020, 1, 1), null), career);
        }

        [Fact]
        public void From_Retired_CareerEndsDayBeforeRetirement()
        {
            var duties = new[]
            {
                Duty("Pilot", new DateTime(2010, 3, 1), new DateTime(2022, 12, 31)),
                Duty("RETIRED", new DateTime(2023, 1, 1)),
            };

            var career = AstronautCareer.From(duties);

            Assert.Equal("RETIRED", career.CurrentDutyTitle);
            Assert.Equal(new DateTime(2022, 12, 31), career.CareerEndDate);
        }

    }
}
