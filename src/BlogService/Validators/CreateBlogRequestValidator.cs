using BlogService.DTOs;
using FluentValidation;

namespace BlogService.Validators;

public class CreateBlogRequestValidator : AbstractValidator<CreateBlogRequestDto>
{
    public CreateBlogRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Content)
            .NotEmpty()
            .MaximumLength(10000);
    }
}
