using BlogService.Data;
using BlogService.Entities;
using BlogService.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BlogService.Repositories;

public class BlogRepository : IBlogRepository
{
    private readonly BlogDbContext _context;

    public BlogRepository(BlogDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Blog blog)
    {
        await _context.Blogs.AddAsync(blog);
    }

    public Task<Blog?> GetByIdAsync(Guid id)
    {
        return _context.Blogs.FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task<List<Blog>> GetAllAsync()
    {
        return _context.Blogs
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public Task<List<Blog>> GetByAuthorAsync(string authorId)
    {
        return _context.Blogs
            .Where(x => x.AuthorId == authorId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<(List<Blog> Items, int TotalCount)> GetPagedAsync(int page, int pageSize)
    {
        var query = _context.Blogs.OrderByDescending(x => x.CreatedAt);
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public void Remove(Blog blog)
    {
        _context.Blogs.Remove(blog);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}
