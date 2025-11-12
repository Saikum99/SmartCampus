using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Smart_Campus.Domain;

namespace Smart_Campus.Infrastructure.ApplicationDbContext
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<ChairMan> ChairMans { get; set; }
        public DbSet<AdmissionUser> AdmissionUsers { get; set; }
    }
}
