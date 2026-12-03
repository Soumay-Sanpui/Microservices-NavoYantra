using AuthService.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ActivityController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;

    public ActivityController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var items = await _dbContext.BlogActivities
            .OrderByDescending(x => x.ReceivedAt)
            .Take(50)
            .Select(x => new
            {
                x.Id,
                x.RoutingKey,
                x.Payload,
                x.ReceivedAt
            })
            .ToListAsync();

        return Ok(items);
    }
}
