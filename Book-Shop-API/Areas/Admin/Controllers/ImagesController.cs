using Book_Shop_API.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Book_Shop_API.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ImagesController : ControllerBase
    {
        private readonly IFileService _fileService;

        public ImagesController(IFileService fileService)
        {
            _fileService = fileService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            try
            {
                if (file == null) return BadRequest("No file uploaded");

                // Validate file type (e.g. only images)
                if (!file.ContentType.StartsWith("image/"))
                {
                    return BadRequest("Only image files are allowed");
                }

                string imageUrl = await _fileService.SaveImageAsync(file, "images/products");
                return Ok(new { url = imageUrl });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteImage([FromQuery] string imageUrl)
        {
            await _fileService.DeleteImageAsync(imageUrl);
            return Ok("Image deleted successfully");
        }
    }
}
