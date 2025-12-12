using Book_Shop_API.DTOs.Requests;
using Book_Shop_API.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Book_Shop_API.DTOs.Responses;

namespace Book_Shop_API.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorService _authorService;

        public AuthorsController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _authorService.GetAllAuthorsAsync();
            return Ok(new ApiResponse<IEnumerable<AuthorResponse>>(result, "Authors retrieved successfully"));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _authorService.GetAuthorByIdAsync(id);
            if (result == null) return NotFound(new ApiResponse<object>("Author not found"));
            return Ok(new ApiResponse<AuthorResponse>(result, "Author retrieved successfully"));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AuthorCreateRequest request)
        {
            var result = await _authorService.CreateAuthorAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, new ApiResponse<AuthorResponse>(result, "Author created successfully"));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AuthorUpdateRequest request)
        {
            if (id != request.Id) return BadRequest(new ApiResponse<object>("ID Mismatch"));
            try
            {
                var result = await _authorService.UpdateAuthorAsync(request);
                return Ok(new ApiResponse<AuthorResponse>(result, "Author updated successfully"));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new ApiResponse<object>("Author not found"));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _authorService.DeleteAuthorAsync(id);
            return Ok(new ApiResponse<object?>(null, "Author deleted successfully"));
        }
    }
}
