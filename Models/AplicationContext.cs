using Microsoft.EntityFrameworkCore;
namespace RepairRequestApp.Models
{
    public class ApplicationContext:DbContext
    {
        public DbSet<RepairRequest> RepairRequests { get; set; }
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
            Database.EnsureCreated();
        }
    }
}
