using BlogService.DTOs;
using BlogService.Validators;

namespace BlogService.Tests;

public class CreateBlogRequestValidatorTests
{
    [Fact]
    public void Validate_FailsWhenTitleIsEmpty()
    {
        var result = new CreateBlogRequestValidator().Validate(new CreateBlogRequestDto
        {
            Title = "",
            Content = "Some content"
        });

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_PassesForACompleteRequest()
    {
        var result = new CreateBlogRequestValidator().Validate(new CreateBlogRequestDto
        {
            Title = "Notes",
            Content = "Some content"
        });

        Assert.True(result.IsValid);
    }
}
