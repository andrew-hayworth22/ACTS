using System.ComponentModel.DataAnnotations;
using StargateAPI.Business.Data;

namespace StargateAPI.Contracts
{
    public record CreatePersonRequest
    {
        [Required, StringLength(FieldLengths.Name)]
        public string Name { get; init; } = string.Empty;
    }
}