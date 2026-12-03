using BlogService.Common.Exceptions;
using BlogService.Data;
using BlogService.DTOs;
using BlogService.Repositories;
using BlogService.Tests.Fakes;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.Blogs;

namespace BlogService.Tests;

public class BlogOperationsTests
{
    [Fact]
    public async Task CreateAsync_SavesBlogAndPublishesEvent()
    {
        var (service, bus, clock) = CreateSut();

        var created = await service.CreateAsync(new CreateBlogRequestDto
        {
            Title = "Hello",
            Content = "World"
        }, "author-1");

        Assert.Equal("Hello", created.Title);
        Assert.Equal(clock.UtcNow, created.CreatedAt);
        var published = Assert.IsType<BlogCreatedEvent>(Assert.Single(bus.Events));
        Assert.Equal(created.Id, published.BlogId);
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsWhenBlogIsMissing()
    {
        var (service, _, _) = CreateSut();

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task UpdateAsync_RejectsADifferentAuthor()
    {
        var (service, _, _) = CreateSut();
        var created = await service.CreateAsync(new CreateBlogRequestDto
        {
            Title = "Hello",
            Content = "World"
        }, "author-1");

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.UpdateAsync(
            created.Id,
            new UpdateBlogRequestDto { Title = "Changed", Content = "Text" },
            "author-2"));
    }

    [Fact]
    public async Task DeleteAsync_PublishesDeletedEvent()
    {
        var (service, bus, _) = CreateSut();
        var created = await service.CreateAsync(new CreateBlogRequestDto
        {
            Title = "Hello",
            Content = "World"
        }, "author-1");

        await service.DeleteAsync(created.Id, "author-1");

        Assert.Contains(bus.Events, item => item is BlogDeletedEvent deleted && deleted.BlogId == created.Id);
    }

    [Fact]
    public async Task GetPagedAsync_ReturnsTheRequestedPage()
    {
        var (service, _, _) = CreateSut();
        await service.CreateAsync(new CreateBlogRequestDto { Title = "One", Content = "A" }, "author-1");
        await service.CreateAsync(new CreateBlogRequestDto { Title = "Two", Content = "B" }, "author-1");
        await service.CreateAsync(new CreateBlogRequestDto { Title = "Three", Content = "C" }, "author-1");

        var page = await service.GetPagedAsync(1, 2);

        Assert.Equal(2, page.Items.Count);
        Assert.Equal(3, page.TotalCount);
        Assert.Equal(2, page.TotalPages);
    }

    private static (Services.BlogService Service, FakeEventBus Bus, FixedDateTimeProvider Clock) CreateSut()
    {
        var options = new DbContextOptionsBuilder<BlogDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new BlogDbContext(options);
        var bus = new FakeEventBus();
        var clock = new FixedDateTimeProvider(new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc));
        var service = new Services.BlogService(new BlogRepository(context), bus, clock);
        return (service, bus, clock);
    }
}
