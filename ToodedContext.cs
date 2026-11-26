
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

public class ToodedContext : DbContext
{
    public DbSet<Toode> Toodetabel => Set<Toode>();
    public DbSet<Kategooria> Kategooriatabel => Set<Kategooria>();
    public DbSet<Kasutaja> Kasutajad => Set<Kasutaja>();

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=Tooded_DB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kategooria>()
            .ToTable("Kategooriatabel");

        modelBuilder.Entity<Toode>()
            .ToTable("Toodetabel");

        modelBuilder.Entity<Kasutaja>()
            .ToTable("Kasutajad");

        // Toote nimetus on kohustuslik ja selle pikkus on piiratud.
        modelBuilder.Entity<Toode>()
            .Property(t => t.Toodenimetus)
            .HasMaxLength(200)
            .IsRequired();

        // Andmebaas ei luba sama nimega tooteid lisada.
        modelBuilder.Entity<Toode>()
            .HasIndex(t => t.Toodenimetus)
            .IsUnique();

        // Kategooria nimetus.
        modelBuilder.Entity<Kategooria>()
            .Property(k => k.KategooriaNimetus)
            .HasMaxLength(100)
            .IsRequired();

        // Ühel kategoorial võib olla mitu toodet.
        modelBuilder.Entity<Toode>()
            .HasOne(t => t.Kategooria)
            .WithMany(k => k.Tooted)
            .HasForeignKey(t => t.KategooriaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Algkategooriad.
        modelBuilder.Entity<Kategooria>().HasData(
            new Kategooria
            {
                Id = 1,
                KategooriaNimetus = "Joogid"
            },
            new Kategooria
            {
                Id = 2,
                KategooriaNimetus = "Puu- ja köögiviljad"
            },
            new Kategooria
            {
                Id = 3,
                KategooriaNimetus = "Maiustused"
            });

        // Näidistooted.
        modelBuilder.Entity<Toode>().HasData(
            new Toode
            {
                Id = 1,
                Toodenimetus = "Vesi 1,5 l",
                Kogus = 30,
                Hind = 0.89f,
                KategooriaId = 1
            },
            new Toode
            {
                Id = 2,
                Toodenimetus = "Apelsinimahl 1 l",
                Kogus = 18,
                Hind = 2.29f,
                KategooriaId = 1
            },
            new Toode
            {
                Id = 3,
                Toodenimetus = "Koola 0,5 l",
                Kogus = 24,
                Hind = 1.59f,
                KategooriaId = 1
            },
            new Toode
            {
                Id = 4,
                Toodenimetus = "Õunad 1 kg",
                Kogus = 20,
                Hind = 1.49f,
                KategooriaId = 2
            },
            new Toode
            {
                Id = 5,
                Toodenimetus = "Banaanid 1 kg",
                Kogus = 15,
                Hind = 1.69f,
                KategooriaId = 2
            },
            new Toode
            {
                Id = 6,
                Toodenimetus = "Tomatid 1 kg",
                Kogus = 12,
                Hind = 2.49f,
                KategooriaId = 2
            },
            new Toode
            {
                Id = 7,
                Toodenimetus = "Piimašokolaad",
                Kogus = 25,
                Hind = 1.79f,
                KategooriaId = 3
            },
            new Toode
            {
                Id = 8,
                Toodenimetus = "Küpsised",
                Kogus = 16,
                Hind = 2.19f,
                KategooriaId = 3
            },
            new Toode
            {
                Id = 9,
                Toodenimetus = "Kummikommid",
                Kogus = 22,
                Hind = 1.29f,
                KategooriaId = 3
            });
    }
}
