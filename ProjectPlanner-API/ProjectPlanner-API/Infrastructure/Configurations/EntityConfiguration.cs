using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectPlanner_API.Domain.Entites;
namespace ProjectPlanner_API.Infrastructure.Configurations
{
    public class ProjectConfiguration :IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.ProjectTitle)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(p => p.ProjectDescription)
                .HasMaxLength(50);
            builder.Property(p => p.CardColor)
                .HasMaxLength(50);

            // IdenityUser Binding so users will be assigned to his project->sections->subtasks
            builder.HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
        
    }
    public class SectionConfiguration : IEntityTypeConfiguration<Section>
    {
        public void Configure(EntityTypeBuilder<Section> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.SectionTitle)
                .IsRequired()
                .HasMaxLength(50);

            // Relationship wiht Project 
            builder.HasOne(s => s.Project)
                .WithMany(p => p.Sections)
                .HasForeignKey(s => s.ProjectId)
                .IsRequired();
        }

    }

    public class SubtaskConfiguration : IEntityTypeConfiguration<Subtask>
    {
        public void Configure(EntityTypeBuilder<Subtask> builder)
        {
            builder.HasKey(st => st.Id);
            builder.Property(st => st.TaskName)
                .IsRequired()
                .HasMaxLength(50);

            // Relationship with Section
            builder.HasOne(st => st.Section)
                .WithMany(s => s.Subtasks)
                .HasForeignKey(st => st.SectionId)
                .IsRequired();
        }
    }
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {

        }

    }
}
