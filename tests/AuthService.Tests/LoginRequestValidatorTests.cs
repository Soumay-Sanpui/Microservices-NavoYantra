using AuthService.DTOs;
using AuthService.Validators;

namespace AuthService.Tests;

public class LoginRequestValidatorTests
{
    private readonly LoginRequestValidator _validator = new();

    [Fact]
    public void Validate_FailsWhenPasswordIsEmpty()
    {
        var result = _validator.Validate(new LoginRequestDto
        {
            Email = "asha@example.com",
            Password = ""
        });

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_PassesForACompleteRequest()
    {
        var result = _validator.Validate(new LoginRequestDto
        {
            Email = "asha@example.com",
            Password = "Password1"
        });

        Assert.True(result.IsValid);
    }
}
