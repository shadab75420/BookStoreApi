using Microsoft.AspNetCore.Mvc;
using BookStoreApi.Data;
using BookStoreApi.Models;

namespace BookStoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        // GET: api/authors
        [HttpGet]
        public ActionResult<IEnumerable<Author>> GetAuthors()
        {
            return Ok(BookStoreData.Authors);
        }

        // GET: api/authors/1/books
        [HttpGet("{authorId}/books")]
        public ActionResult<IEnumerable<Book>> GetBooksByAuthor(int authorId)
        {
            var books = BookStoreData.Books
                .Where(b => b.AuthorId == authorId)
                .ToList();

            if (books.Count == 0)
            {
                return NotFound("No books found for this author");
            }

            return Ok(books);
        }

        // POST: api/authors
        [HttpPost]
        public ActionResult CreateAuthor(Author author)
        {
            author.Id = BookStoreData.Authors.Max(a => a.Id) + 1;

            BookStoreData.Authors.Add(author);

            return Ok(author);
        }
    }
}