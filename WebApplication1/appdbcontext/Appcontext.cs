using Microsoft.EntityFrameworkCore;
using WebApplication1.models;

namespace WebApplication1.appdbcontext
{
    public class Appcontext : DbContext
    {


        public Appcontext(DbContextOptions options):base(options) { }


        public DbSet<customer> customers { get; set; }

        public DbSet<Category> categories { get; set; }

        public DbSet<artpieces> artpieces { get; set; }

        public DbSet<loyaltycard> loyaltycard { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<customer>()
                .HasOne(n => n.loyaltycard)
                .WithOne(b => b.customer)
                ;


            modelBuilder.Entity<customer>()
               .HasMany(n => n.artpieces)
               .WithOne(b => b.customer);


            modelBuilder.Entity<artpieces>()
               .HasMany(n => n.categories)
               .WithMany(b => b.artpieces);


        }


    }
}
