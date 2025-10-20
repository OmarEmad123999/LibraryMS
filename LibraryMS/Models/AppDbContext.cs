using Microsoft.EntityFrameworkCore;

namespace LibraryMS.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options){ }
        public DbSet<User> Users { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Borrowing> Borrowings { get; set; }
        public DbSet<MemberShipCard> Memberships { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasMany(b => b.Authors).WithMany(c => c.Books);
            modelBuilder.Entity<Genre>().HasMany(c => c.Books).WithOne(v => v.genre).HasForeignKey(c => c.GenreId);
            modelBuilder.Entity<User>().HasMany(c => c.borrowings).WithOne(v => v.user).HasForeignKey(c => c.UserId);
            modelBuilder.Entity<Book>().HasMany(x=>x.borrowings).WithOne(y=> y.book).HasForeignKey(c => c.BookId);
            modelBuilder.Entity<User>().HasOne(c => c.MemberShip).WithOne(u => u.user).HasForeignKey<MemberShipCard>(c => c.UserId);

            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = " Fiction" },
                  new Genre { Id = 2, Name = " Science" },
                    new Genre { Id = 3, Name = " History" },
                     new Genre { Id = 4, Name = " Fantasy" },
                      new Genre { Id = 5, Name = " Self-Help" }//010
            );
            modelBuilder.Entity<Author>().HasData(
                 new Author { Id=1 , Name="Nagib" , Bio= "Fiction Writer" },
                    new Author { Id = 2, Name = "Omar", Bio = "Science Writer" },
                       new Author { Id = 3, Name = "Yassin", Bio = "Fantasy Writer" },
                         new Author { Id = 4, Name = "Kareem", Bio = "Self-Help Writer" },
                         new Author { Id = 5, Name = "Sayed", Bio = "History Writer" }
                );
        }
    }
}
