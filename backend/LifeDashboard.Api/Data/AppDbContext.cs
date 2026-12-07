using Microsoft.EntityFrameworkCore;

namespace LifeDashboard.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Goal> Goals => Set<Goal>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Goal>(goal =>
        {
            // Enums gravados como texto ("Training") para o banco ser legível.
            goal.Property(g => g.Area).HasConversion<string>().HasMaxLength(20);
            goal.Property(g => g.AreaName).HasMaxLength(50);
            goal.Property(g => g.Title).HasMaxLength(200);
            goal.Property(g => g.Unit).HasMaxLength(30);
            goal.HasIndex(g => g.Area);
        });

        modelBuilder.Entity<TaskItem>(task =>
        {
            task.Property(t => t.Title).HasMaxLength(200);
            task.Property(t => t.Type).HasConversion<string>().HasMaxLength(20);
            task.Property(t => t.Frequency).HasConversion<string>().HasMaxLength(20);
            // Days fica como número: é uma combinação de bits (ver WeekDays).
            task.Property(t => t.Unit).HasMaxLength(30);

            // Excluir uma meta exclui as tarefas dela.
            task.HasOne(t => t.Goal)
                .WithMany(g => g.Tasks)
                .HasForeignKey(t => t.GoalId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
