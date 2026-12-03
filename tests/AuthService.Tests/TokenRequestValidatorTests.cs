using AuthService.DTOs;
using AuthService.Validators;

namespace AuthService.Tests;

public class TokenRequestValidatorTests
{
    [Fact]
    public void Refresh_FailsWhenTokenIsEmpty()
    {
        var result = new RefreshRequestValidator().Validate(new RefreshRequestDto());

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Logout_FailsWhenTokenIsEmpty()
    {
        var result = new LogoutRequestValidator().Validate(new LogoutRequestDto());

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Refresh_PassesWhenTokenIsPresent()
    {
        var result = new RefreshRequestValidator().Validate(new RefreshRequestDto
        {
            RefreshToken = "token"
        });

        Assert.True(result.IsValid);
    }
}
