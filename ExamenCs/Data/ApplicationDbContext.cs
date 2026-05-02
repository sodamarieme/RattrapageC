using Microsoft.EntityFrameworkCore;
using ExamenCs.Models;

namespace ExamenCs.Data;

/// <summary>
/// Contexte de base de données pour l'application GRH.
/// Utilise PostgreSQL et Npgsql comme provider.
/// Applique les conventions snake_case et configure les relations Fluent API.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
        // Lazy loading activé via dynamique proxy
    }

    public DbSet<Departement> Departements { get; set; }
    public DbSet<Poste> Postes { get; set; }
    public DbSet<Employe> Employes { get; set; }
    public DbSet<Contrat> Contrats { get; set; }
    public DbSet<Evaluation> Evaluations { get; set; }
    public DbSet<Conge> Conges { get; set; }

protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder
                .UseNpgsql("Host=localhost;Database=grh_db;Username=postgres;Password=postgres;Port=5432")
                .LogTo(Console.WriteLine);
        }

        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Convention : snake_case pour les colonnes et tables
        modelBuilder.HasDefaultSchema("public");

        // ==================== DEPARTEMENT ====================
        modelBuilder.Entity<Departement>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(6);
            entity.HasIndex(e => e.Code).IsUnique();
            entity.HasMany(e => e.Employes)
                .WithOne(e => e.Departement)
                .HasForeignKey(e => e.DepartementId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(e => e.Postes)
                .WithOne(p => p.Departement)
                .HasForeignKey(p => p.DepartementId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==================== POSTE ====================
        modelBuilder.Entity<Poste>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SalaireMin).HasPrecision(12, 2);
            entity.Property(e => e.SalaireMax).HasPrecision(12, 2);
            entity.HasOne(e => e.Departement)
                .WithMany(d => d.Postes)
                .HasForeignKey(e => e.DepartementId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(e => e.Employes)
                .WithOne(e => e.Poste)
                .HasForeignKey(e => e.PosteId)
                .OnDelete(DeleteBehavior.Restrict);
            // Index composite
            entity.HasIndex(e => new { e.DepartementId, e.Intitule }).IsUnique();
        });

        // ==================== EMPLOYE ====================
        modelBuilder.Entity<Employe>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Matricule).IsRequired().HasMaxLength(20);
            entity.HasIndex(e => e.Matricule).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasOne(e => e.Departement)
                .WithMany(d => d.Employes)
                .HasForeignKey(e => e.DepartementId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Poste)
                .WithMany(p => p.Employes)
                .HasForeignKey(e => e.PosteId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(e => e.Contrats)
                .WithOne(c => c.Employe)
                .HasForeignKey(c => c.EmployeId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(e => e.Evaluations)
                .WithOne(e => e.Employe)
                .HasForeignKey(e => e.EmployeId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(e => e.Conges)
                .WithOne(c => c.Employe)
                .HasForeignKey(c => c.EmployeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ==================== CONTRAT ====================
        modelBuilder.Entity<Contrat>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SalaireBase).HasPrecision(12, 2);
            entity.Property(e => e.TypeContrat).HasConversion<int>();
            entity.HasOne(e => e.Employe)
                .WithMany(e => e.Contrats)
                .HasForeignKey(e => e.EmployeId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.EmployeId, e.DateDebut }).IsUnique()
                .HasFilter("date_fin IS NULL");
        });

        // ==================== EVALUATION ====================
        modelBuilder.Entity<Evaluation>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Note).HasPrecision(4, 2);
            entity.HasOne(e => e.Employe)
                .WithMany(e => e.Evaluations)
                .HasForeignKey(e => e.EmployeId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.EmployeId, e.Periode }).IsUnique();
        });

        // ==================== CONGE ====================
        modelBuilder.Entity<Conge>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TypeConge).HasConversion<int>();
            entity.Property(e => e.Statut).HasConversion<int>();
            entity.HasOne(e => e.Employe)
                .WithMany(e => e.Conges)
                .HasForeignKey(e => e.EmployeId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.EmployeId, e.DateDebut });
        });
    }
}
