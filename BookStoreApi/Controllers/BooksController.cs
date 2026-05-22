using Microsoft.AspNetCore.Mvc;
using BookStoreApi.Data;
using BookStoreApi.Models;

namespace BookStoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        // GET: api/books
        [HttpGet]
        public ActionResult<IEnumerable<Book>> GetBooks()
        {
            return Ok(BookStoreData.Books);
        }

        // GET: api/books/1
        [HttpGet("{id}")]
        public ActionResult<Book> GetBookById(int id)
        {
            var book = BookStoreData.Books
                .FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return NotFound("Book not found");
            }

            return Ok(book);
        }

        // POST: api/books
        [HttpPost]
        public ActionResult CreateBook(Book book)
        {
            book.Id = BookStoreData.Books.Max(b => b.Id) + 1;

            BookStoreData.Books.Add(book);

            return Ok(book);
        }

        // PUT: api/books/1
        [HttpPut("{id}")]
        public ActionResult UpdateBook(int id, Book updatedBook)
        {
            var book = BookStoreData.Books
                .FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return NotFound("Book not found");
            }

            book.Title = updatedBook.Title;
            book.PublicationYear = updatedBook.PublicationYear;
            book.AuthorId = updatedBook.AuthorId;

            return Ok(book);
        }

        // DELETE: api/books/1
        [HttpDelete("{id}")]
        public ActionResult DeleteBook(int id)
        {
            var book = BookStoreData.Books
                .FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return NotFound("Book not found");
            }

            BookStoreData.Books.Remove(book);

            return Ok("Book deleted successfully");
        }
    }
}