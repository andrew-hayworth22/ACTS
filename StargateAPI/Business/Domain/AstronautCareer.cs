using StargateAPI.Business.Data;
using System.Diagnostics.Eventing.Reader;

namespace StargateAPI.Business.Domain
{
    public record AstronautCareer(string CurrentRank, string CurrentDutyTitle, DateTime? CareerStartDate, DateTime? CareerEndDate)
    {
        public const string RetiredTitle = "RETIRED";
        public static bool IsRetiredTitle(string title) => string.Equals(title, RetiredTitle, StringComparison.OrdinalIgnoreCase);

        public static AstronautCareer From(IEnumerable<AstronautDuty> duties)
        {
            var list = duties.ToList();
            if (list.Count == 0)
            {
                return new(string.Empty, string.Empty, null, null);
            }

            var current = list.FirstOrDefault(d => d.EndDate == null);
            var retired = list.FirstOrDefault(d => IsRetiredTitle(d.Title));

            return new(
                current?.Rank ?? string.Empty,
                current?.Title ?? string.Empty,
                list.Min(d => d.StartDate),
                retired?.StartDate.AddDays(-1)
            );
        }
    }
}
