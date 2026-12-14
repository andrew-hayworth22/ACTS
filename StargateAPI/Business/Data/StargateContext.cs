using Microsoft.EntityFrameworkCore;
using System.Data;

namespace StargateAPI.Business.Data
{
    public class StargateContext : DbContext
    {
        public IDbConnection Connection => Database.GetDbConnection();
        public DbSet<Log> Logs { get; set; }
        public DbSet<Person> People { get; set; }
        public DbSet<AstronautDuty> AstronautDuties { get; set; }

        public StargateContext(DbContextOptions<StargateContext> options)
        : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StargateContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

        public async Task SeedDataAsync()
        {
            if (await People.AnyAsync())
                return;

            People.AddRange(
                new Person { Name = "John Doe" },
                new Person
                {
                    Name = "Jane Doe",
                    AstronautDuties = new List<AstronautDuty>
                    {
                        new AstronautDuty
                        {
                            StartDate = DateTime.Now,
                            Title = "Commander",
                            Rank = "1LT"
                        }
                    }
                }
            );

            await SaveChangesAsync();
        }
    }
}
