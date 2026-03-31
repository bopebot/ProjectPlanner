using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using ProjectPlanner_API.Domain.Entites;

namespace ProjectPlanner_API.Infrastructure.Data
{
    public class ApplicationDbContext(DbContextOptions options)
       : IdentityDbContext<User>(options)
    {
        public virtual DbSet<Project> Projects { get; set; }
        public virtual DbSet<Section> Sections { get; set; }
        public virtual DbSet<Subtask> Subtasks{ get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
        }

    }
}
