using BlogService.DTOs;
using BlogService.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BlogController : ControllerBase
{
    private readonly IBlogService _blogService;

    public BlogController(IBlogService blogService)
    {
        _blogService = blogService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBlogRequestDto request)
    {
        var authorId = GetAuthorId();
        return Ok(await _blogService.CreateAsync(request, authorId));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _blogService.GetAllAsync());
    }

    [HttpGet("paged")]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        return Ok(await _blogService.GetPagedAsync(page, pageSize));
    }

    [HttpGet("author/{authorId}")]
    public async Task<IActionResult> GetByAuthor(string authorId)
    {
        return Ok(await _blogService.GetByAuthorAsync(authorId));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        return Ok(await _blogService.GetByIdAsync(id));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateBlogRequestDto request)
    {
        var authorId = GetAuthorId();
        return Ok(await _blogService.UpdateAsync(id, request, authorId));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var authorId = GetAuthorId();
        await _blogService.DeleteAsync(id, authorId);
        return NoContent();
    }

    private string GetAuthorId()
    {
        return User.FindFirst("sub")?.Value
               ?? throw new UnauthorizedAccessException("Author id is missing from the token.");
    }
}
