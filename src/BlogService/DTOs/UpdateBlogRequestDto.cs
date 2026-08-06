namespace BlogService.DTOs;

public class UpdateBlogRequestDto
{
    public string Title {get; set;} = string.Empty;
    public string Content { get; set; } = string.Empty;
}