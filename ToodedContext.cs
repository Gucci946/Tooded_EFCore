using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

// DbContext on EF Core'i ühendus rakenduse ja andmebaasi vahel.
public class ToodedContext : DbContext
{
    public DbSet<Toode> Toodetabel => Set<Toode>();
    public DbSet<Kategooria> Kategooriatabel => Set<Kategooria>();
    public DbSet<Kasutaja> Kasutajad => Set<Kasutaja>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=Tooded_DB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kategooria>().ToTable("Kategooriatabel");
        modelBuilder.Entity<Toode>().ToTable("Toodetabel");
        modelBuilder.Entity<Kasutaja>().ToTable("Kasutajad");

        modelBuilder.Entity<Toode>()
            .HasOne(t => t.Kategooria)
            .WithMany(k => k.Tooded)
            .HasForeignKey(t => t.KategooriaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Algkategooriad.
        modelBuilder.Entity<Kategooria>().HasData(
            new Kategooria { Id = 1, Kategooria_nimetus = "Joogid", Kirjeldus = "Külmad ja kuumad joogid" },
            new Kategooria { Id = 2, Kategooria_nimetus = "Puu- ja köögiviljad", Kirjeldus = "Värsked puu- ja köögiviljad" },
            new Kategooria { Id = 3, Kategooria_nimetus = "Maiustused", Kirjeldus = "Šokolaadid ja muud maiustused" });

        // Näidistooted, et pood oleks kohe pärast esimest käivitamist täidetud.
        modelBuilder.Entity<Toode>().HasData(
            new Toode { Id = 1, Toodenimetus = "Vesi 1,5 l", Kogus = 30, Hind = 0.89m, KategooriaId = 1 },
            new Toode { Id = 2, Toodenimetus = "Apelsinimahl 1 l", Kogus = 18, Hind = 2.29m, KategooriaId = 1 },
            new Toode { Id = 3, Toodenimetus = "Koola 0,5 l", Kogus = 24, Hind = 1.59m, KategooriaId = 1 },
            new Toode { Id = 4, Toodenimetus = "Õunad 1 kg", Kogus = 20, Hind = 1.49m, KategooriaId = 2 },
            new Toode { Id = 5, Toodenimetus = "Banaanid 1 kg", Kogus = 15, Hind = 1.69m, KategooriaId = 2 },
            new Toode { Id = 6, Toodenimetus = "Tomatid 1 kg", Kogus = 12, Hind = 2.49m, KategooriaId = 2 },
            new Toode { Id = 7, Toodenimetus = "Piimašokolaad", Kogus = 25, Hind = 1.79m, KategooriaId = 3 },
            new Toode { Id = 8, Toodenimetus = "Küpsised", Kogus = 16, Hind = 2.19m, KategooriaId = 3 },
            new Toode { Id = 9, Toodenimetus = "Kummikommid", Kogus = 22, Hind = 1.29m, KategooriaId = 3 });
    }
}
