using BlogService.DTOs;

namespace BlogService.Interfaces;

public interface IBlogService
{
    Task<BlogResponseDto> CreateAsync(CreateBlogRequestDto request, string authorId);
    Task<IEnumerable<BlogResponseDto>> GetAllAsync();
    Task<BlogResponseDto> GetByIdAsync(Guid id);
    Task<BlogResponseDto> UpdateAsync(Guid id, UpdateBlogRequestDto request, string authorId);
    Task DeleteAsync(Guid id, string authorId);
}
