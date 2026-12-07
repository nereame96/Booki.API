using Booki.API.DTOs;
using Booki.API.Results;

namespace Booki.API.Interfaces
{
    public interface IAuthorService
    {
        Task<IEnumerable<AuthorDTO>> GetAll();

        Task<AuthorDTO?> GetById(int id);

        Task<AuthorDTO> Create(CreateAuthorDTO createAuthorDto);

        Task<bool> Update(int id, UpdateAuthorDTO updateAuthorDTO);

        Task<DeleteAuthorResult> Delete(int id);
    }
}
