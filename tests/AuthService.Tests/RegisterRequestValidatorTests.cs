using AuthService.DTOs;
using AuthService.Validators;

namespace AuthService.Tests;

public class RegisterRequestValidatorTests
{
    private readonly RegisterRequestValidator _validator = new();

    [Fact]
    public void Validate_FailsWhenEmailIsInvalid()
    {
        var result = _validator.Validate(new RegisterRequestDto
        {
            FullName = "Asha Rao",
            Email = "not-an-email",
            Password = "Password1",
            ConfirmPassword = "Password1"
        });

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_FailsWhenPasswordsDoNotMatch()
    {
        var result = _validator.Validate(new RegisterRequestDto
        {
            FullName = "Asha Rao",
            Email = "asha@example.com",
            Password = "Password1",
            ConfirmPassword = "Password2"
        });

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_PassesForACompleteRequest()
    {
        var result = _validator.Validate(new RegisterRequestDto
        {
            FullName = "Asha Rao",
            Email = "asha@example.com",
            Password = "Password1",
            ConfirmPassword = "Password1"
        });

        Assert.True(result.IsValid);
    }
}
