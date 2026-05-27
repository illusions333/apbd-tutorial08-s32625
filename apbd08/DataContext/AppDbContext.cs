using Microsoft.EntityFrameworkCore;
using apbd08.Models;

namespace apbd08.DataContext;

public class AppDbContext : DbContext
{
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<PC> PCs { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }
    
    protected AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComponentManufacturer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Abbreviation).HasMaxLength(30).IsRequired();
            entity.Property(e => e.FullName).HasMaxLength(300).IsRequired();
            entity.Property(e => e.FoundationDate).HasColumnType("date").IsRequired();
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<ComponentType>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Abbreviation).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });
        modelBuilder.Entity<PC>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Weight).HasColumnType("float(5)").IsRequired();
            entity.Property(e => e.Warranty).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnType("datetime").IsRequired();
            entity.Property(e => e.Stock).IsRequired();
        });

        modelBuilder.Entity<Component>(entity =>
        {
            entity.HasKey(e => e.Code);
            entity.Property(e => e.Code).HasMaxLength(10).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(300).IsRequired();
            entity.Property(e => e.Description).HasColumnType("nvarchar(max)").IsRequired();
        });
        
        modelBuilder.Entity<PCComponent>(entity =>
        {
            entity.HasKey(e => new { e.PCId, e.ComponentCode });
            entity.Property(e => e.Amount).IsRequired();
        });

        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer { Id = 1, Abbreviation = "ASUS", FullName = "ASUSTeK Computer Inc.", FoundationDate = new DateOnly(1989, 4, 2) },
            new ComponentManufacturer { Id = 2, Abbreviation = "MSI", FullName = "Micro-Star International Co.", FoundationDate = new DateOnly(1986, 8, 4) },
            new ComponentManufacturer { Id = 3, Abbreviation = "SMSNG", FullName = "Samsung Electronics Co.", FoundationDate = new DateOnly(1969, 1, 13) }
        );

        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType { Id = 1, Abbreviation = "GPU", Name = "Graphics Processing Unit" },
            new ComponentType { Id = 2, Abbreviation = "CPU", Name = "Central Processing Unit" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Random Access Memory" }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component { Code = "GPU-001", Name = "ASUS RTX 4070", Description = "High-end gaming GPU", ComponentManufacturerId = 1, ComponentTypeId = 1 },
            new Component { Code = "CPU-001", Name = "MSI Core Frozr", Description = "High performance CPU cooler", ComponentManufacturerId = 2, ComponentTypeId = 2 },
            new Component { Code = "RAM-001", Name = "Samsung DDR5 32GB", Description = "High speed DDR5 memory module", ComponentManufacturerId = 3, ComponentTypeId = 3 }
        );

        modelBuilder.Entity<PC>().HasData(
            new PC { Id = 1, Name = "Gaming Pro X", Weight = 4.5f, Warranty = 24, CreatedAt = new DateTime(2024, 1, 15), Stock = 10 },
            new PC { Id = 2, Name = "Workstation Z", Weight = 6.2f, Warranty = 36, CreatedAt = new DateTime(2024, 3, 20), Stock = 5 },
            new PC { Id = 3, Name = "Budget Build B", Weight = 3.8f, Warranty = 12, CreatedAt = new DateTime(2024, 6, 1), Stock = 20 }
        );

        modelBuilder.Entity<PCComponent>().HasData(
            new PCComponent { PCId = 1, ComponentCode = "GPU-001", Amount = 1 },
            new PCComponent { PCId = 1, ComponentCode = "CPU-001", Amount = 1 },
            new PCComponent { PCId = 2, ComponentCode = "RAM-001", Amount = 2 },
            new PCComponent { PCId = 3, ComponentCode = "CPU-001", Amount = 1 },
            new PCComponent { PCId = 3, ComponentCode = "RAM-001", Amount = 1 }
        );
    }
}