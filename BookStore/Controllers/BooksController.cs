using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        // static private List<Book> books = new()
        // {
        //     new() { Id = 1, Title = "1984", Author = "George Orwell", YearPublished = new DateTime(1949, 6, 8) },
        //     new() { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee", YearPublished = new DateTime(1960, 7, 11) },
        //     new() { Id = 3, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", YearPublished = new DateTime(1925, 4, 10) },
        //     new() { Id = 4, Title = "Pride and Prejudice", Author = "Jane Austen", YearPublished = new DateTime(1813, 1, 28) },
        //     new() { Id = 5, Title = "The Hobbit", Author = "J.R.R. Tolkien", YearPublished = new DateTime(1937, 9, 21) },
        //     new() { Id = 6, Title = "Brave New World", Author = "Aldous Huxley", YearPublished = new DateTime(1932, 8, 1) },
        //     new() { Id = 7, Title = "The Catcher in the Rye", Author = "J.D. Salinger", YearPublished = new DateTime(1951, 7, 16) },

        // };
        private readonly BookStoreContext _context;
        public BooksController(BookStoreContext context) {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Book>>> GetBooks()
        // returning list of books
        {
            return Ok(await _context.Books.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBook(int id)
        // returning a specific book by id
        {
            var book=await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<Book>> CreateBook(Book book)
        {
            if (book == null)
            {
                return BadRequest("Book cannot be null");
            }
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, Book updatedBook)
        {
            var book=await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            book.Id = updatedBook.Id;
            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.YearPublished = updatedBook.YearPublished;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book=await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
