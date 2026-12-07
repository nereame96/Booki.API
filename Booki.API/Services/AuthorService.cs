using Booki.API.DTOs;
using Booki.API.Entities;
using Booki.API.Interfaces;
using Booki.API.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Booki.API.Services
{
    public class AuthorService : IAuthorService 
    {
        private readonly ApplicationDbContext context;

        public AuthorService(ApplicationDbContext context)
        {
            this.context = context;
        }
    
        public async Task<IEnumerable<AuthorDTO>> GetAll()
        {
            return await context.Authors
                .Select(a => new AuthorDTO
                {
                    Id = a.Id,
                    Name = a.Name,
                    Books = a.Books!
                    .Select(b => new BookBriefDTO
                    {
                        Id = b.Id,
                        Title = b.Title,
                        Pages = b.Pages,
                        Genre = b.Genre
                    }).ToList(),
                }).ToListAsync();
        }

        public async Task<AuthorDTO?> GetById(int id)
        {
            return await context.Authors
                .Where(a => a.Id == id)
                .Select(a => new AuthorDTO
                {
                    Id = a.Id,
                    Name = a.Name,
                    Books = a.Books!
                    .Select(b => new BookBriefDTO
                    {
                        Id = b.Id,
                        Title = b.Title,
                        Pages = b.Pages,
                        Genre = b.Genre
                    }).ToList()
                }).FirstOrDefaultAsync();
        }

        public async Task<AuthorDTO> Create(CreateAuthorDTO createAuthorDto)
        {
            var author = new Author
            {
                Name = createAuthorDto.Name
            };

            context.Add(author);
            await context.SaveChangesAsync();
            return new AuthorDTO 
            { 
                Id = author.Id,
                Name = author.Name,
            };
        }

        public async Task<bool> Update(int id, UpdateAuthorDTO updateAuthorDTO)
        {
            var author = await context.Authors.FirstOrDefaultAsync(a => a.Id == id);

            if (author is null)
            {
                return false;
            }

            author.Name = updateAuthorDTO.Name;

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<DeleteAuthorResult> Delete(int id)
        {
            var hasBooks = await context.Books.AnyAsync(b => b.AuthorId == id);

            if (hasBooks)
            {
                return DeleteAuthorResult.HasBooks;
            }

            var authorDeleted = await context.Authors.Where(a => a.Id == id).ExecuteDeleteAsync();

            if (authorDeleted == 0)
            {
                return DeleteAuthorResult.NotFound;
            }

            return DeleteAuthorResult.Deleted;
        }

    }
}
