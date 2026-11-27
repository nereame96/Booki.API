using Booki.API.DTOs;
using Booki.API.Entities;
using Booki.API.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;

namespace Booki.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly ApplicationDbContext context;

        public BooksController(ApplicationDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<IEnumerable<BookDTO>> Get()
        {
            return await context.Books
                .Select(b => new BookDTO
                {
                    Id = b.Id,
                    Title = b.Title,
                    AuthorId = b.AuthorId,
                    AuthorName = b.Author!.Name,
                    Pages = b.Pages,
                    Genre = b.Genre,
                    ReadingStatus = b.ReadingStatus,
                    Rating = b.Rating,
                    Notes = b.Notes,
                    StartDate = b.StartDate,
                    FinishDate = b.FinishDate
                })
                .ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<BookDTO>> Get(int id)
        {
            var book = await context.Books
                .Where(b => b.Id == id)
                .Select(b => new BookDTO
                {
                    Id = b.Id,
                    Title = b.Title,
                    AuthorId = b.AuthorId,
                    AuthorName = b.Author!.Name,
                    Pages = b.Pages,
                    Genre = b.Genre,
                    ReadingStatus = b.ReadingStatus,
                    Rating = b.Rating,
                    Notes = b.Notes,
                    StartDate = b.StartDate,
                    FinishDate = b.FinishDate
                }
                ).FirstOrDefaultAsync();

            if ( book is null )
            {
                return NotFound();
            }

            return book;
        }

        [HttpPost]
        public async Task<ActionResult> Post(CreateBookDTO createBookDTO)
        {
            var authorExist =  await context.Authors.AnyAsync(a => a.Id == createBookDTO.AuthorId);

            if (!authorExist)
            {
                return BadRequest("The author does not exist.");
            }

            var userExist = await context.Users.AnyAsync(a => a.Id == createBookDTO.AuthorId);

            if (!userExist)
            {
                return BadRequest("The user does not exist.");
            }

            var book = new Book
            {
                Title = createBookDTO.Title,
                AuthorId = createBookDTO.AuthorId,
                Pages = createBookDTO.Pages,
                Genre = createBookDTO.Genre,
                ReadingStatus = createBookDTO.ReadingStatus,
                Rating = createBookDTO.Rating,
                Notes = createBookDTO.Notes,
                UserId = createBookDTO.UserId,
            };

            

            context.Add(book);
            await context.SaveChangesAsync();
            return Ok();

        }

    }
}
