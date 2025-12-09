using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Infrastructure.Persistence;

public class TalentoPlusDbContext : DbContext
{
    public TalentoPlusDbContext(DbContextOptions<TalentoPlusDbContext> options)
        : base(options) { }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Department>(e =>
        {
            e.ToTable("departments");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(120).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Employee>(e =>
        {
            e.ToTable("employees");
            e.HasKey(x => x.Id);

            e.Property(x => x.Document).HasMaxLength(30).IsRequired();
            e.HasIndex(x => x.Document).IsUnique();

            e.Property(x => x.FirstName).HasMaxLength(120).IsRequired();
            e.Property(x => x.LastName).HasMaxLength(120).IsRequired();

            e.Property(x => x.Address).HasMaxLength(200).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(40).IsRequired();

            e.Property(x => x.Email).HasMaxLength(150).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();

            e.Property(x => x.Position).HasMaxLength(120).IsRequired();
            e.Property(x => x.Salary).HasPrecision(18, 2);

            e.Property(x => x.ProfessionalProfile).HasMaxLength(500).IsRequired();

            e.HasOne(x => x.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(x => x.DepartmentId);
        });
    }
}