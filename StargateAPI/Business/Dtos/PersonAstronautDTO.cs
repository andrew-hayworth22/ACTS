using StargateAPI.Business.Data;
using StargateAPI.Business.Domain;

namespace StargateAPI.Business.Dtos
{
    public class PersonAstronautDTO
    {
        public int PersonId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string CurrentRank { get; set; } = string.Empty;

        public string CurrentDutyTitle { get; set; } = string.Empty;

        public DateTime? CareerStartDate { get; set; }

        public DateTime? CareerEndDate { get; set; }

        public static PersonAstronautDTO From(Person person)
        {
            var detail = AstronautCareer.From(person.AstronautDuties);

            return new PersonAstronautDTO
            {
                PersonId = person.Id,
                Name = person.Name,
                CurrentRank = detail.CurrentRank,
                CurrentDutyTitle = detail.CurrentDutyTitle,
                CareerStartDate = detail.CareerStartDate,
                CareerEndDate = detail.CareerEndDate
            };
        }
    }
}
