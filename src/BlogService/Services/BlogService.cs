using BlogService.Common.Exceptions;
using BlogService.DTOs;
using BlogService.Entities;
using BlogService.Interfaces;
using Shared.Contracts.Blogs;
using Shared.Helpers;
using Shared.Messaging;

namespace BlogService.Services;

public class BlogService : IBlogService
{
    private readonly IBlogRepository _repository;
    private readonly IEventBus _eventBus;
    private readonly IDateTimeProvider _clock;

    public BlogService(IBlogRepository repository, IEventBus eventBus, IDateTimeProvider clock)
    {
        _repository = repository;
        _eventBus = eventBus;
        _clock = clock;
    }

    public async Task<BlogResponseDto> CreateAsync(CreateBlogRequestDto request, string authorId)
    {
        var blog = new Blog
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Content = request.Content.Trim(),
            AuthorId = Guard.NotNullOrWhiteSpace(authorId, nameof(authorId)),
            CreatedAt = _clock.UtcNow
        };

        await _repository.AddAsync(blog);
        await _repository.SaveChangesAsync();

        await _eventBus.PublishAsync(new BlogCreatedEvent
        {
            BlogId = blog.Id,
            Title = blog.Title,
            UserId = blog.AuthorId,
            CreatedAt = blog.CreatedAt
        });

        return Map(blog);
    }

    public async Task<IEnumerable<BlogResponseDto>> GetAllAsync()
    {
        var blogs = await _repository.GetAllAsync();
        return blogs.Select(Map);
    }

    public async Task<IEnumerable<BlogResponseDto>> GetByAuthorAsync(string authorId)
    {
        var blogs = await _repository.GetByAuthorAsync(Guard.NotNullOrWhiteSpace(authorId, nameof(authorId)));
        return blogs.Select(Map);
    }

    public async Task<PagedResult<BlogResponseDto>> GetPagedAsync(int page, int pageSize)
    {
        if (page < 1)
            page = 1;

        if (pageSize < 1 || pageSize > 50)
            pageSize = 10;

        var (items, totalCount) = await _repository.GetPagedAsync(page, pageSize);

        return new PagedResult<BlogResponseDto>
        {
            Items = items.Select(Map).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<BlogResponseDto> GetByIdAsync(Guid id)
    {
        var blog = await _repository.GetByIdAsync(id);
        if (blog is null)
            throw new NotFoundException("Blog not found.");

        return Map(blog);
    }

    public async Task<BlogResponseDto> UpdateAsync(Guid id, UpdateBlogRequestDto request, string authorId)
    {
        var blog = await _repository.GetByIdAsync(id);
        if (blog is null)
            throw new NotFoundException("Blog not found.");

        if (blog.AuthorId != authorId)
            throw new UnauthorizedAccessException("You are not allowed to update this blog.");

        blog.Title = request.Title.Trim();
        blog.Content = request.Content.Trim();
        blog.UpdatedAt = _clock.UtcNow;
        await _repository.SaveChangesAsync();

        await _eventBus.PublishAsync(new BlogUpdatedEvent
        {
            BlogId = blog.Id,
            Title = blog.Title,
            UserId = blog.AuthorId,
            UpdatedAt = blog.UpdatedAt.Value
        });

        return Map(blog);
    }

    public async Task DeleteAsync(Guid id, string authorId)
    {
        var blog = await _repository.GetByIdAsync(id);
        if (blog is null)
            throw new NotFoundException("Blog not found.");

        if (blog.AuthorId != authorId)
            throw new UnauthorizedAccessException("You are not allowed to delete this blog.");

        _repository.Remove(blog);
        await _repository.SaveChangesAsync();

        await _eventBus.PublishAsync(new BlogDeletedEvent
        {
            BlogId = blog.Id,
            UserId = blog.AuthorId,
            DeletedAt = _clock.UtcNow
        });
    }

    private static BlogResponseDto Map(Blog blog)
    {
        return new BlogResponseDto
        {
            Id = blog.Id,
            Title = blog.Title,
            Content = blog.Content,
            AuthorId = blog.AuthorId,
            CreatedAt = blog.CreatedAt,
            UpdatedAt = blog.UpdatedAt
        };
    }
}
