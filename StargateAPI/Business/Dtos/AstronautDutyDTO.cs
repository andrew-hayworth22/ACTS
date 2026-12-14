using StargateAPI.Business.Data;

namespace StargateAPI.Business.Dtos
{
    public class AstronautDutyDTO
    {
        public int Id { get; set; }
        public string Rank { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public static AstronautDutyDTO From(AstronautDuty duty) => new()
        {
            Id = duty.Id,
            Rank = duty.Rank,
            Title = duty.Title,
            StartDate = duty.StartDate,
            EndDate = duty.EndDate
        };
    }
}
