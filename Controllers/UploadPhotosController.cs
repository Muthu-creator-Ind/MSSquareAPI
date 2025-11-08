using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MSSquareAPI.Data;
using MSSquareAPI.Models;

namespace MSSquareAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UploadPhotosController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public UploadPhotosController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ✅ POST: api/UploadPhotos/upload/{albumId}
        [HttpPost("upload/{albumId}")]
        public async Task<IActionResult> UploadPhoto(int albumId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var album = await _context.Albums.FirstOrDefaultAsync(a => a.AlbumId == albumId);
            if (album == null)
                return NotFound("Album not found.");

            // Save folder path
            var uploadPath = Path.Combine(_env.WebRootPath, "uploads", albumId.ToString());
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            // Save file to disk
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Save photo record
            var photo = new Photo
            {
                AlbumId = albumId,
                FileName = fileName,
                FilePath = $"/uploads/{albumId}/{fileName}",
                UploadedDate = DateTime.UtcNow
            };

            _context.Photos.Add(photo);
            await _context.SaveChangesAsync();

            return Ok(photo);
        }

        // ✅ GET: api/UploadPhotos/{albumId}
        [HttpGet("{albumId}")]
        public async Task<IActionResult> GetPhotos(int albumId)
        {
            var photos = await _context.Photos.Where(p => p.AlbumId == albumId).ToListAsync();
            return Ok(photos);
        }
    }
}
