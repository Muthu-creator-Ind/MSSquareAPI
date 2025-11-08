using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MSSquareAPI.Data;
using MSSquareAPI.Models;
using System.Security.Claims;
using System.Web;

namespace MSSquareAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminDashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminDashboardController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/AdminDashboard/albums/{adminEmail}
        [HttpGet("albums/{adminEmail}")]
        public async Task<IActionResult> GetAlbumsByAdmin(string adminEmail)
        {
            
            var albums = await _context.Albums
                .Where(a => a.CreatedBy == adminEmail)
                .Include(a=>a.Photos)
                .ToListAsync();

            if (albums == null || !albums.Any())
                return NotFound("No albums found for this admin");

            return Ok(albums);
        }
        
        // ✅ POST: api/AdminDashboard/album
        [HttpPost("album")]
        public async Task<IActionResult> CreateAlbum(Album album)
        {
            if (album == null)
                return BadRequest("Invalid album data");


            // Get the current user's email
            //var userEmail = User.Identity?.Name; // often the username/email
                                                 // Or if you store email as a claim:
                                                 // var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
           // var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            //album.CreatedBy = userEmail;
            album.CreatedDate = DateTime.UtcNow;

            await _context.Albums.AddAsync(album);
            await _context.SaveChangesAsync();

            return Ok(album);
        }

        // ✅ GET: api/AdminDashboard/photos/{albumId}
        [HttpGet("photos/{albumId}")]
        public async Task<IActionResult> GetPhotosByAlbum(int albumId)
        {
            var photos = await _context.Photos
                .Where(p => p.AlbumId == albumId)
                .ToListAsync();

            return Ok(photos);
        }

        // ✅ POST: api/AdminDashboard/download
        [HttpPost("download")]
        public async Task<IActionResult> DownloadSelected([FromBody] List<int> photoIds)
        {
            var selectedPhotos = await _context.Photos
                .Where(p => photoIds.Contains(p.PhotoId))
                .ToListAsync();

            // Return URLs or compressed zip
            return Ok(selectedPhotos);
        }
    }
}
