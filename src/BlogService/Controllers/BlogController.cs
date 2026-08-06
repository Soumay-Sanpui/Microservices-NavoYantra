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
        // Implementing stateless authentication.
        var authorId = User.FindFirst("sub")?.Value
                       ?? throw new UnauthorizedAccessException();
        return Ok(await _blogService.CreateAsync(request, authorId));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _blogService.GetAllAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        return Ok(await _blogService.GetByIdAsync(id));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateBlogRequestDto request)
    {
        var authorId = User.FindFirst("sub")?.Value
            ?? throw new UnauthorizedAccessException();
        
        return Ok(await _blogService.UpdateAsync(id, request, authorId));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var authorId = User.FindFirst("sub")?.Value
            ?? throw new UnauthorizedAccessException();
        
        await _blogService.DeleteAsync(id, authorId);
        return NoContent();
    }
}