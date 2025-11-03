using BiteMeBaby.Data;
using BiteMeBaby.Migrations;
using BiteMeBaby.Models;
using BiteMeBaby.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiteMeBaby.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileUploadController : ControllerBase
    {
        private readonly UserDbContext _context;
        public FileUploadController(UserDbContext context)
        {
            _context = context;
        }
        // Pagination Logic End
        [Authorize(Roles ="Admin")]
        [HttpGet("All")]
        public async Task<IActionResult> GetAll(int pageNumber=1,int pageSize = 6, string? searchTerm = null, string? category = null) 
        {
            if(pageNumber <= 0) pageNumber = 1;
            if (pageSize <= 0) pageSize = 6;
            // Search Query and filter logic and isactive logic

            //var query = _context.FileUploads.Where(f => f.Isactive).AsQueryable();
            var query = _context.FileUploads.AsQueryable();
            // apply search filter by the search in all products
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var lowerSearchTerm = searchTerm.ToLower();
                query = query.Where(f =>
                    f.Name.ToLower().Contains(lowerSearchTerm) ||
                    f.Category.ToLower().Contains(lowerSearchTerm) ||
                    f.Price.ToString().ToLower().Contains(lowerSearchTerm) ||
                    f.Description.ToLower().Contains(lowerSearchTerm));
            }
            // Apply category filter
            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(f => f.Category == category);
            }
            // count toatal filter items after applying the search and category filters
            var totalItems = await query.CountAsync();
            //var totalItems = await _context.FileUploads.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            var items = await query
                .OrderBy(f => f.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            var response = new
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = totalPages,
                Items = items
            };
            return Ok(response);
        }



        
        [HttpGet("User/All")]
        public async Task<IActionResult> GetUserAll(int pageNumber = 1, int pageSize = 6, string? searchTerm = null, string? category = null)
        {
            if (pageNumber <= 0) pageNumber = 1;
            if (pageSize <= 0) pageSize = 6;
            // Search Query and filter logic and isactive logic

            var query = _context.FileUploads.Where(f => f.Isactive).AsQueryable();
            //var query = _context.FileUploads.AsQueryable();
            // apply search filter by the search in all products
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var lowerSearchTerm = searchTerm.ToLower();
                query = query.Where(f =>
                    f.Name.ToLower().Contains(lowerSearchTerm) ||
                     f.Category.ToLower().Contains(lowerSearchTerm) ||
                    f.Price.ToString().ToLower().Contains(lowerSearchTerm) ||
                    f.Description.ToLower().Contains(lowerSearchTerm));
            }
            // Apply category filter
            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(f => f.Category == category);
            }
            // count toatal filter items after applying the search and category filters
            var totalItems = await query.CountAsync();
            //var totalItems = await _context.FileUploads.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            var items = await query
                .OrderBy(f => f.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            var response = new
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = totalPages,
                Items = items
            };
            return Ok(response);
        }



        //Paginations logic 
        //[HttpGet("All")]
        ////public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 5)
        //public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 6)
        //{
        //    //if (pageNumber <= 0) pageNumber = 1;
        //    //if (pageSize <= 0) pageSize = 6;

        //    // Count the total number of items in the FileUploads table
        //    var totalItems = await _context.FileUploads.CountAsync();

        //    // Calculate the total number of pages based on total items and page size
        //    var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        //    // Retrieve the paginated list of items from the database
        //    var items = await _context.FileUploads
        //        .OrderBy(f => f.Id) // Sort items by Id (you can change sorting if needed)
        //        .Skip((pageNumber - 1) * pageSize) // Skip items to get to the current page's first item
        //        .Take(pageSize)   // Take only 'pageSize' number of items for this page
        //        .ToListAsync();

        //    var response = new
        //    {
        //        PageNumber = pageNumber,    // Current page number
        //        PageSize = pageSize,        // Number of items per page
        //        TotalItems = totalItems,    // Total number of items in the database
        //        TotalPages = totalPages,    // Total number of pages calculated
        //        Items = items               // List of items for the current page
        //    };
        //    return Ok(response);
        //}



        // POST api/fileupload
        [Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<IActionResult> PostFile([FromForm] FileUploadDto file)
        {
            if (file.File == null || file.File.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadedFiles");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            //var fileName = Guid.NewGuid()+Path.GetExtension(file.FileName);
            var fileName = Path.GetFileName(file.File.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.File.CopyToAsync(fileStream);
            }
            // Public URL
            //var fileUrl = $"/UploadedFiles/{fileName}";
            var fileUrl = $"{Request.Scheme}://{Request.Host}/UploadedFiles/{fileName}";

            //Save to DB
            var entity = new Fileupload
            {
                Name = file.Name,
                Price = file.Price,
                Description = file.Description,
                Category = file.Category,
                Rating = file.Rating,
                TotalProductQuantity= file.TotalProductQuantity,
                Isactive = file.Isactive,
                ImageUrl = fileUrl

            };
            _context.FileUploads.Add(entity);
            await _context.SaveChangesAsync();
            return Ok(new { FileUrl = fileUrl, Message = "File uploaded successfully!" });
        }

        // PUT api/<ProductssController>/5
        [Authorize(Roles ="Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromForm] FileDto product)
        {
            if (id != product.Id)
            {
                return BadRequest();
            }
            var existingproduct = await _context.FileUploads.FindAsync(id);
            if (existingproduct == null)
            {
                return NotFound();
            }
            //existingproduct.Id = id;
            existingproduct.Name = product.Name;
            existingproduct.Price = product.Price;
            existingproduct.Description = product.Description;
            existingproduct.TotalProductQuantity = product.TotalProductQuantity;
            existingproduct.Isactive = product.Isactive;
            existingproduct.Category = existingproduct.Category;
            existingproduct.Rating = existingproduct.Rating;
            await _context.SaveChangesAsync();
            return Ok(existingproduct);
        }

    }
}


