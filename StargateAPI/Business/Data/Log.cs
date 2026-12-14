using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace StargateAPI.Business.Data
{
    public class Log
    {
        public int Id { get; set; }
        public DateTime TimestampUtc { get; set; }
        public LogLevel Level { get; set; }
        public string RequestName { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? Exception { get; set; }
        public double DurationMs { get; set; }
        public string? TraceId { get; set; }
    }

    public class LogConfiguration : IEntityTypeConfiguration<Log>
    {
        public void Configure(EntityTypeBuilder<Log> builder)
        {
            builder.ToTable("Log");
            builder.Property(l => l.Level).HasConversion<string>().HasMaxLength(20);
            builder.Property(l => l.RequestName).HasMaxLength(200);
            builder.HasIndex(l => l.TimestampUtc);
        }
    }
}
