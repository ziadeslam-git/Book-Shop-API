using Book_Shop_API.DTOs.Requests;
using Book_Shop_API.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Book_Shop_API.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")] // Ensure role name matches constants, assuming 'Admin'
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BookCreateRequest request)
        {
            var result = await _bookService.CreateBookAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BookUpdateRequest request)
        {
            if (id != request.Id) return BadRequest("ID Mismatch");
            var result = await _bookService.UpdateBookAsync(request);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _bookService.DeleteBookAsync(id);
            return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _bookService.GetBookByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] BookFilterRequest filter)
        {
            // Admin might want list without complex filtering too, but using same service for consistency.
            // Or use simplified getAll if implemented. For now using filtered getAll.
            var result = await _bookService.GetAllBooksAsync(filter);
            return Ok(result);
        }

        [HttpPost("{bookId}/promotion/{promotionId}")]
        public async Task<IActionResult> AssignPromotion(int bookId, int promotionId)
        {
            await _bookService.AssignPromotionToBookAsync(bookId, promotionId);
            return Ok("Promotion assigned successfully");
        }

        [HttpDelete("{bookId}/promotion")]
        public async Task<IActionResult> RemovePromotion(int bookId)
        {
            await _bookService.RemovePromotionFromBookAsync(bookId);
            return Ok("Promotion removed successfully");
        }
    }
}
