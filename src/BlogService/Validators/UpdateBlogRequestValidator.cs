using BlogService.DTOs;
using FluentValidation;

namespace BlogService.Validators;

public class UpdateBlogRequestValidator : AbstractValidator<UpdateBlogRequestDto>
{
    public UpdateBlogRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Content)
            .NotEmpty()
            .MaximumLength(10000);
    }
}
