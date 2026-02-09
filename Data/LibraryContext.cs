using LibraryManagementSystem_Bincom_Test_Intermediate.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem_Bincom_Test_Intermediate.Data


{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "1984", Author = "George Orwell", ISBN = "111", CopiesAvailable = 5, TimesBorrowed = 10 },
            new Book { Id = 2, Title = "Animal Farm", Author = "George Orwell", ISBN = "222", CopiesAvailable = 3, TimesBorrowed = 8 },
            new Book { Id = 3, Title = "Dune", Author = "Frank Herbert", ISBN = "333", CopiesAvailable = 4, TimesBorrowed = 15 },
            new Book { Id = 4, Title = "Foundation", Author = "Isaac Asimov", ISBN = "444", CopiesAvailable = 6, TimesBorrowed = 12 },
            new Book { Id = 5, Title = "Hobbit", Author = "J.R.R. Tolkien", ISBN = "555", CopiesAvailable = 2, TimesBorrowed = 20 }
            );
        }
    }


}
