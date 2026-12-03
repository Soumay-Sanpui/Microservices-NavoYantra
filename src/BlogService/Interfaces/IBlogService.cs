using BlogService.DTOs;
using Shared.Helpers;

namespace BlogService.Interfaces;

public interface IBlogService
{
    Task<BlogResponseDto> CreateAsync(CreateBlogRequestDto request, string authorId);
    Task<IEnumerable<BlogResponseDto>> GetAllAsync();
    Task<IEnumerable<BlogResponseDto>> GetByAuthorAsync(string authorId);
    Task<PagedResult<BlogResponseDto>> GetPagedAsync(int page, int pageSize);
    Task<BlogResponseDto> GetByIdAsync(Guid id);
    Task<BlogResponseDto> UpdateAsync(Guid id, UpdateBlogRequestDto request, string authorId);
    Task DeleteAsync(Guid id, string authorId);
}
