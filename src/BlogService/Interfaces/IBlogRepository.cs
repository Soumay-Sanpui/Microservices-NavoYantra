using BlogService.Entities;

namespace BlogService.Interfaces;

public interface IBlogRepository
{
    Task AddAsync(Blog blog);
    Task<Blog?> GetByIdAsync(Guid id);
    Task<List<Blog>> GetAllAsync();
    Task<List<Blog>> GetByAuthorAsync(string authorId);
    Task<(List<Blog> Items, int TotalCount)> GetPagedAsync(int page, int pageSize);
    void Remove(Blog blog);
    Task SaveChangesAsync();
}
