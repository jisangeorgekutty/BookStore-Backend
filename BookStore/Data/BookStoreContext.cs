using System;
using System.Security.Cryptography.X509Certificates;
using BookStore.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Data;

public class BookStoreContext : DbContext
{
    public BookStoreContext(DbContextOptions<BookStoreContext> options) : base(options){}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "1984", Author = "George Orwell", YearPublished = new DateTime(1949, 6, 8) },
            new Book { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee", YearPublished = new DateTime(1960, 7, 11) },
            new Book { Id = 3, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", YearPublished = new DateTime(1925, 4, 10) },
            new Book { Id = 4, Title = "Pride and Prejudice", Author = "Jane Austen", YearPublished = new DateTime(1813, 1, 28) },
            new Book { Id = 5, Title = "The Hobbit", Author = "J.R.R. Tolkien", YearPublished = new DateTime(1937, 9, 21) },
            new Book { Id = 6, Title = "Brave New World", Author = "Aldous Huxley", YearPublished = new DateTime(1932, 8, 1) },
            new Book { Id = 7, Title = "The Catcher in the Rye", Author = "J.D. Salinger", YearPublished = new DateTime(1951, 7, 16) }
        );
    }
        public DbSet<Book> Books { get; set; }
    
}
