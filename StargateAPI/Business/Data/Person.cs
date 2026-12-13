using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel.DataAnnotations.Schema;

namespace StargateAPI.Business.Data
{
    [Table("Person")]
    public class Person
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public virtual ICollection<AstronautDuty> AstronautDuties { get; set; } = new HashSet<AstronautDuty>();

    }

    public class PersonConfiguration : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.ToTable("Person");

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100)
                .UseCollation("NOCASE");

            builder.HasIndex(p => p.Name).IsUnique();

            builder.HasMany(z => z.AstronautDuties)
                .WithOne(z => z.Person)
                .HasForeignKey(z => z.PersonId);
        }
    }
}
