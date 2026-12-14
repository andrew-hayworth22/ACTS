using System.ComponentModel.DataAnnotations;
using StargateAPI.Business.Data;

namespace StargateAPI.Contracts
{
    public record CreateDutyRequest
    {
        [Required, StringLength(FieldLengths.Rank)]
        public string Rank { get; init; } = string.Empty;

        [Required, StringLength(FieldLengths.Title)]
        public string DutyTitle { get; init; } = string.Empty;

        [Required]
        public DateTime? DutyStartDate { get; init; }
    }
}