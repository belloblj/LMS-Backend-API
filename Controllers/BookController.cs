using LMS.Models;
using LMS2Ctrl_Mod.Models;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        // GET: api/book
        [HttpGet]
        public IActionResult GetAllBooks()
        {
            return Ok("GetAllBooks: return list of books");
        }

        // GET: api/book/5
        [HttpGet("{id:int}")]
        public IActionResult GetBookById(int id)
        {
            return Ok($"GetBookById: return book with id = {id}");
        }

        // POST: api/book
        [HttpPost]
        public IActionResult CreateBook([FromBody] Book book)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok("CreateBook: book created (stub)");
        }

        // PUT: api/book/5
        [HttpPut("{id:int}")]
        public IActionResult UpdateBook(int id, [FromBody] Book book)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok($"UpdateBook: book with id = {id} updated (stub)");
        }

        // DELETE: api/book/5
        [HttpDelete("{id:int}")]
        public IActionResult DeleteBook(int id)
        {
            return Ok($"DeleteBook: book with id = {id} deleted (stub)");
        }
    }
}