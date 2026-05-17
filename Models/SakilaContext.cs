using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SakilaApp.Models;

namespace SakilaApp.Models;

public class SakilaContext : IdentityDbContext<IdentityUser>
{
    public SakilaContext(DbContextOptions<SakilaContext> options) : base(options)
    {
    }

    public DbSet<Film> Films { get; set; }
    public DbSet<Actor> Actors { get; set; } = null!;
    public DbSet<FilmActor> FilmActors { get; set; } = null!;
    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Inventory> Inventories { get; set; } = null!;
    public DbSet<Store> Stores { get; set; } = null!;
    public DbSet<Rental> Rentals { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        // Ignorar entidades de Sakila en snapshots de migraciones
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurar acceso a tablas existentes de Sakila (sin migraciones)
        // Solo mapear columnas para lectura/escritura, no para migraciones

        modelBuilder.Entity<Film>()
            .ToTable("film")
            .HasKey(x => x.FilmId);
        modelBuilder.Entity<Film>()
            .Property(x => x.FilmId).HasColumnName("film_id");
        modelBuilder.Entity<Film>()
            .Property(x => x.Title).HasColumnName("title");
        modelBuilder.Entity<Film>()
            .Property(x => x.Description).HasColumnName("description");
        modelBuilder.Entity<Film>()
            .Property(x => x.ReleaseYear).HasColumnName("release_year");
        modelBuilder.Entity<Film>()
            .Property(x => x.RentalDuration).HasColumnName("rental_duration");
        modelBuilder.Entity<Film>()
            .Property(x => x.RentalRate).HasColumnName("rental_rate");
        modelBuilder.Entity<Film>()
            .Property(x => x.Length).HasColumnName("length");
        modelBuilder.Entity<Film>()
            .Property(x => x.ReplacementCost).HasColumnName("replacement_cost");
        modelBuilder.Entity<Film>()
            .Property(x => x.Rating).HasColumnName("rating");
        modelBuilder.Entity<Film>()
            .Property(x => x.LanguageId).HasColumnName("language_id");
        modelBuilder.Entity<Film>()
            .Property(x => x.OriginalLanguageId).HasColumnName("original_language_id");
        modelBuilder.Entity<Film>()
            .Property(x => x.LastUpdate).HasColumnName("last_update");
        modelBuilder.Entity<Film>()
            .Property(x => x.IsDeleted).HasColumnName("is_deleted");

        modelBuilder.Entity<Actor>()
            .ToTable("actor")
            .HasKey(x => x.ActorId);
        modelBuilder.Entity<Actor>()
            .Property(x => x.ActorId).HasColumnName("actor_id");
        modelBuilder.Entity<Actor>()
            .Property(x => x.FirstName).HasColumnName("first_name");
        modelBuilder.Entity<Actor>()
            .Property(x => x.LastName).HasColumnName("last_name");
        modelBuilder.Entity<Actor>()
            .Property(x => x.LastUpdate).HasColumnName("last_update");

        modelBuilder.Entity<FilmActor>()
            .ToTable("film_actor")
            .HasKey(x => new { x.ActorId, x.FilmId });
        modelBuilder.Entity<FilmActor>()
            .Property(x => x.ActorId).HasColumnName("actor_id");
        modelBuilder.Entity<FilmActor>()
            .Property(x => x.FilmId).HasColumnName("film_id");
        modelBuilder.Entity<FilmActor>()
            .Property(x => x.LastUpdate).HasColumnName("last_update");

        modelBuilder.Entity<Customer>()
            .ToTable("customer")
            .HasKey(x => x.CustomerId);
        modelBuilder.Entity<Customer>().Property(x => x.CustomerId).HasColumnName("customer_id");
        modelBuilder.Entity<Customer>().Property(x => x.StoreId).HasColumnName("store_id");
        modelBuilder.Entity<Customer>().Property(x => x.FirstName).HasColumnName("first_name");
        modelBuilder.Entity<Customer>().Property(x => x.LastName).HasColumnName("last_name");
        modelBuilder.Entity<Customer>().Property(x => x.Email).HasColumnName("email");
        modelBuilder.Entity<Customer>().Property(x => x.AddressId).HasColumnName("address_id");
        modelBuilder.Entity<Customer>().Property(x => x.Active).HasColumnName("active");
        modelBuilder.Entity<Customer>().Property(x => x.CreateDate).HasColumnName("create_date");
        modelBuilder.Entity<Customer>().Property(x => x.LastUpdate).HasColumnName("last_update");
        modelBuilder.Entity<Customer>().Property(x => x.IsDeleted).HasColumnName("is_deleted");

        modelBuilder.Entity<Category>()
            .ToTable("category")
            .HasKey(x => x.CategoryId);
        modelBuilder.Entity<Category>().Property(x => x.CategoryId).HasColumnName("category_id");
        modelBuilder.Entity<Category>().Property(x => x.Name).HasColumnName("name");
        modelBuilder.Entity<Category>().Property(x => x.LastUpdate).HasColumnName("last_update");
        modelBuilder.Entity<Category>().Property(x => x.IsDeleted).HasColumnName("is_deleted");

        modelBuilder.Entity<Inventory>()
            .ToTable("inventory")
            .HasKey(x => x.InventoryId);
        modelBuilder.Entity<Inventory>().Property(x => x.InventoryId).HasColumnName("inventory_id");
        modelBuilder.Entity<Inventory>().Property(x => x.FilmId).HasColumnName("film_id");
        modelBuilder.Entity<Inventory>().Property(x => x.StoreId).HasColumnName("store_id");
        modelBuilder.Entity<Inventory>().Property(x => x.LastUpdate).HasColumnName("last_update");
        modelBuilder.Entity<Inventory>().Property(x => x.IsDeleted).HasColumnName("is_deleted");
        modelBuilder.Entity<Inventory>().HasOne(x => x.Film).WithMany().HasForeignKey(x => x.FilmId);

        modelBuilder.Entity<Store>()
            .ToTable("store")
            .HasKey(x => x.StoreId);
        modelBuilder.Entity<Store>().Property(x => x.StoreId).HasColumnName("store_id");
        modelBuilder.Entity<Store>().Property(x => x.ManagerStaffId).HasColumnName("manager_staff_id");
        modelBuilder.Entity<Store>().Property(x => x.AddressId).HasColumnName("address_id");
        modelBuilder.Entity<Store>().Property(x => x.LastUpdate).HasColumnName("last_update");
        modelBuilder.Entity<Store>().Property(x => x.IsDeleted).HasColumnName("is_deleted");

        modelBuilder.Entity<Rental>()
            .ToTable("rental")
            .HasKey(x => x.RentalId);
        modelBuilder.Entity<Rental>().Property(x => x.RentalId).HasColumnName("rental_id");
        modelBuilder.Entity<Rental>().Property(x => x.RentalDate).HasColumnName("rental_date");
        modelBuilder.Entity<Rental>().Property(x => x.InventoryId).HasColumnName("inventory_id");
        modelBuilder.Entity<Rental>().Property(x => x.CustomerId).HasColumnName("customer_id");
        modelBuilder.Entity<Rental>().Property(x => x.ReturnDate).HasColumnName("return_date");
        modelBuilder.Entity<Rental>().Property(x => x.StaffId).HasColumnName("staff_id");
        modelBuilder.Entity<Rental>().Property(x => x.LastUpdate).HasColumnName("last_update");
        modelBuilder.Entity<Rental>().Property(x => x.IsDeleted).HasColumnName("is_deleted");
        modelBuilder.Entity<Rental>().HasOne(x => x.Inventory).WithMany().HasForeignKey(x => x.InventoryId);
        modelBuilder.Entity<Rental>().HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId);
    }
}