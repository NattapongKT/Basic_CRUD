using BookApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers
{
    [ApiController]
    [Route(template: "api/[controller]")]
    public class BooksController : ControllerBase
    {
        private static List<Book> books = new List<Book>()
        {
            new Book { Id = 1, Title = "leanCode",Description = "Book for learning leanCode" , Author = "Robert C. Martin", Year = 2026, Created = DateTime.Now},
            new Book { Id = 2, Title = "C# learning",Description = "Book for learning C# Advance" , Author = "Jack M. Luther", Year = 2024, Created = DateTime.Now}
        };

        //Get: api/books
        [HttpGet]
        public ActionResult<IEnumerable<Book>> GetBooks()
        {
            return Ok(books);
        }

        //Get: api/books/{id}
        [HttpGet(template: "{id}")]
        public ActionResult<Book> GetBook(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(books);
        }

        // Post: api/books
        [HttpPost]

        public ActionResult<Book> CreateBook(Book book)
        {
            // ตรวจสอบก่อนว่ามีข้อมูลใน List ไหม ถ้าไม่มีให้เริ่มที่ 1 ถ้ามีให้หา Max แล้ว +1
            book.Id = books.Any() ? books.Max(b => b.Id) + 1 : 1;
            books.Add(book);
            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
        }

        // Put: api/books/1
        [HttpPost(template: "{id}")]
        public ActionResult UpdateBook(int id, Book updatedBook)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            book.Title = updatedBook.Title;
            book.Description = updatedBook.Description;
            book.Author = updatedBook.Author;
            book.Year = updatedBook.Year;
            book.Created = updatedBook.Created;
            return NoContent();
        }

        // Delete: api/books/1
        [HttpDelete(template: "{id}")]

        public ActionResult DeleteBook(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            { 
                return NotFound();
            }
            books.Remove(book);
            return NoContent();
        }
    }
}
