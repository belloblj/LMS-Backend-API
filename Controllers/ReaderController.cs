using Microsoft.AspNetCore.Mvc;
using LMS.Models;

namespace LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReaderController : ControllerBase
    {
        // GET: api/reader
        [HttpGet]
        public IActionResult GetAllReaders()
        {
            return Ok("GetAllReaders: return list of readers");
        }

        // GET: api/reader/5
        [HttpGet("{id:int}")]
        public IActionResult GetReaderById(int id)
        {
            return Ok($"GetReaderById: return reader with id = {id}");
        }

        // POST: api/reader
        [HttpPost]
        public IActionResult CreateReader([FromBody] Reader reader)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok("CreateReader: reader created (stub)");
        }

        // PUT: api/reader/5
        [HttpPut("{id:int}")]
        public IActionResult UpdateReader(int id, [FromBody] Reader reader)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok($"UpdateReader: reader with id = {id} updated (stub)");
        }

        // DELETE: api/reader/5
        [HttpDelete("{id:int}")]
        public IActionResult DeleteReader(int id)
        {
            return Ok($"DeleteReader: reader with id = {id} deleted (stub)");
        }
    }
}