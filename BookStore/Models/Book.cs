using System;

namespace BookStore.Models;

public class Book
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public DateTime YearPublished { get; set; }
}
