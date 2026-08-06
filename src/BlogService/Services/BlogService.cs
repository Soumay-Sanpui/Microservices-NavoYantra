using BlogService.Data;
using BlogService.DTOs;
using BlogService.Entities;
using BlogService.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BlogService.Services;

public class BlogService : IBlogService
{
    private readonly BlogDbContext _context;

    public BlogService(BlogDbContext context)
    {
        _context = context;
    }
    
    public async Task<BlogResponseDto> CreateAsync(CreateBlogRequestDto request, string authorId)
    {
        var blog = new Blog
        {
            Title = request.Title,
            Content = request.Content,
            AuthorId = authorId
        };

        _context.Blogs.Add(blog);
        await _context.SaveChangesAsync();
        return new BlogResponseDto()
        {
            Id = blog.Id,
            Title = blog.Title,
            Content = blog.Content,
            AuthorId = blog.AuthorId,
            CreatedAt = blog.CreatedAt
        };
    }

    public async Task<IEnumerable<BlogResponseDto>> GetAllAsync()
    {
        return await _context.Blogs
            .Select(x => new BlogResponseDto()
            {
                Id = x.Id,
                Title = x.Title,
                Content = x.Content,
                AuthorId = x.AuthorId,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync(); // Actual query will be executed here.
    }

    public async Task<BlogResponseDto> GetByIdAsync(Guid id)
    {
        var blog = await _context.Blogs.FirstOrDefaultAsync(x => x.Id == id);
        if (blog == null)
            throw new Exception("Blog not found.");

        return new BlogResponseDto
        {
            Id = blog.Id,
            Title = blog.Title,
            Content = blog.Content,
            AuthorId = blog.AuthorId,
            CreatedAt = blog.CreatedAt
        };
    }

    public async Task<BlogResponseDto> UpdateAsync(Guid id, UpdateBlogRequestDto request, string authorId)
    {
        var blog = await _context.Blogs.FirstOrDefaultAsync(x => x.Id == id);
        if (blog == null)
            throw new Exception("Blog not found.");

        if (blog.AuthorId != authorId)
            throw new UnauthorizedAccessException();
        
        blog.Title = request.Title;
        blog.Content = request.Content;
        blog.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        
        return new BlogResponseDto
        {
            Id = blog.Id,
            Title = blog.Title,
            Content = blog.Content,
            AuthorId = blog.AuthorId,
            CreatedAt = blog.CreatedAt
        };
    }

    public async Task DeleteAsync(Guid id, string authorId)
    {
        var blog = await _context.Blogs.FirstOrDefaultAsync(x => x.Id == id);
        if (blog == null)
            throw new Exception("Blog not found.");
        
        if(blog.AuthorId != authorId)
            throw new UnauthorizedAccessException();

        _context.Blogs.Remove(blog);
        await _context.SaveChangesAsync();
    }
}