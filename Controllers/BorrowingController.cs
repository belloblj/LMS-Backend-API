using Microsoft.AspNetCore.Mvc;
using LMS.Models;

namespace LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BorrowingController : ControllerBase
    {
        // GET: api/borrowing
        [HttpGet]
        public IActionResult GetAllBorrowings()
        {
            return Ok("GetAllBorrowings: return list of borrowings");
        }

        // GET: api/borrowing/5
        [HttpGet("{id:int}")]
        public IActionResult GetBorrowingById(int id)
        {
            return Ok($"GetBorrowingById: return borrowing with id = {id}");
        }

        // POST: api/borrowing
        [HttpPost]
        public IActionResult CreateBorrowing([FromBody] Borrowing borrowing)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok("CreateBorrowing: borrowing created (stub)");
        }

        // PUT: api/borrowing/5
        [HttpPut("{id:int}")]
        public IActionResult UpdateBorrowing(int id, [FromBody] Borrowing borrowing)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok($"UpdateBorrowing: borrowing with id = {id} updated (stub)");
        }

        // DELETE: api/borrowing/5
        [HttpDelete("{id:int}")]
        public IActionResult DeleteBorrowing(int id)
        {
            return Ok($"DeleteBorrowing: borrowing with id = {id} deleted (stub)");
        }
    }
}