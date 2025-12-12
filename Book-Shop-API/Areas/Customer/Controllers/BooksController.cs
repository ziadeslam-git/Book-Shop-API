using Book_Shop_API.DTOs.Requests;
using Book_Shop_API.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Book_Shop_API.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Route("api/customer/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] BookFilterRequest filter)
        {
            var result = await _bookService.GetAllBooksAsync(filter);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _bookService.GetBookByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }
    }
}
