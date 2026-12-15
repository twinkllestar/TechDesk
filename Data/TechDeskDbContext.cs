using Microsoft.EntityFrameworkCore;
using TechDesk.Models;

namespace TechDesk.Data;

// inherit from DbContext the primary class responsible for interacting with the database in Entity Framework Core.
public class TechDeskDbContext : DbContext // is database entry, 是 EF Core 提供的一个对象，负责协调一次数据库访问。
{
    public TechDeskDbContext(DbContextOptions<TechDeskDbContext> options)
        : base(options)
    {
    }

//table entry
    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<Asset> Assets => Set<Asset>();

    public DbSet<Ticket> Tickets => Set<Ticket>();

    public DbSet<TicketComment> TicketComments => Set<TicketComment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(employee => employee.EmployeeId);
            entity.Property(employee => employee.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(employee => employee.LastName).IsRequired().HasMaxLength(100);
            entity.Property(employee => employee.Email).IsRequired().HasMaxLength(256);
            entity.Property(employee => employee.Department).HasMaxLength(100);
            entity.Property(employee => employee.Role).HasConversion<string>().HasMaxLength(20);
            entity.HasIndex(employee => employee.Email).IsUnique();
        });

        modelBuilder.Entity<Asset>(entity =>
        {
            entity.HasKey(asset => asset.AssetId);
            entity.Property(asset => asset.AssetTag).IsRequired().HasMaxLength(50);
            entity.Property(asset => asset.Name).IsRequired().HasMaxLength(150);
            entity.Property(asset => asset.Type).HasConversion<string>().HasMaxLength(30);
            entity.Property(asset => asset.SerialNumber).HasMaxLength(100);
            entity.Property(asset => asset.Status).HasConversion<string>().HasMaxLength(30);
            entity.HasIndex(asset => asset.AssetTag).IsUnique();

            entity.HasOne(asset => asset.AssignedEmployee)
                .WithMany(employee => employee.Assets)
                .HasForeignKey(asset => asset.AssignedEmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(ticket => ticket.TicketId);
            entity.Property(ticket => ticket.Title).IsRequired().HasMaxLength(200);
            entity.Property(ticket => ticket.Description).IsRequired();
            entity.Property(ticket => ticket.Category).HasConversion<string>().HasMaxLength(20);
            entity.Property(ticket => ticket.Priority).HasConversion<string>().HasMaxLength(20);
            entity.Property(ticket => ticket.Status).HasConversion<string>().HasMaxLength(20);

            entity.HasOne(ticket => ticket.Employee)
                .WithMany(employee => employee.SubmittedTickets)
                .HasForeignKey(ticket => ticket.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(ticket => ticket.AssignedTechnician)
                .WithMany(employee => employee.AssignedTickets)
                .HasForeignKey(ticket => ticket.AssignedTechnicianId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(ticket => ticket.Asset)
                .WithMany(asset => asset.Tickets)
                .HasForeignKey(ticket => ticket.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(ticket => ticket.Status);
            entity.HasIndex(ticket => ticket.Priority);
            entity.HasIndex(ticket => ticket.CreatedAt);
            entity.HasIndex(ticket => ticket.AssignedTechnicianId);
        });

        modelBuilder.Entity<TicketComment>(entity =>
        {
            entity.HasKey(comment => comment.CommentId);
            entity.Property(comment => comment.Content).IsRequired();

            entity.HasOne(comment => comment.Ticket)
                .WithMany(ticket => ticket.Comments)
                .HasForeignKey(comment => comment.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(comment => comment.Employee)
                .WithMany(employee => employee.TicketComments)
                .HasForeignKey(comment => comment.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
