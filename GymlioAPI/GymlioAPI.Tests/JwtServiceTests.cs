using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GymlioAPI.Options;
using GymlioAPI.Services.Implementations;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NSubstitute;

namespace GymlioAPI.Tests;

public class JwtServiceTests
{
    private const string UserId = "12345";
    private const string Username = "testUser";
    private const string TestIssuer = "TestIssuer";
    private const string TestAudience = "TestAudience";
    private const string TestKey = "ThisIsAVeryLongSecretKeyForTestingPurposesOnly123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    [Fact]
    public void GenerateJwtToken_ValidInputs_ReturnsValidToken()
    {
        // Arrange
        var jwtOptions = CreateJwtOptions();
        var optionsMock = Substitute.For<IOptions<JwtOptions>>();
        optionsMock.Value.Returns(jwtOptions);

        var jwtService = new JwtService(optionsMock);

        // Act
        var token = jwtService.GenerateJwtToken(UserId, Username);

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);
        Assert.True(IsValidJwtFormat(token));
        
        var tokenHandler = new JwtSecurityTokenHandler();
        var jsonToken = tokenHandler.ReadJwtToken(token);
        
        Assert.Equal(TestIssuer, jsonToken.Issuer);
        Assert.Contains(TestAudience, jsonToken.Audiences);
        Assert.Equal(UserId, jsonToken.Subject);
        Assert.Equal(Username, jsonToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Name)?.Value);
        Assert.True(jsonToken.ValidTo > DateTime.UtcNow);
        Assert.True(jsonToken.ValidTo <= DateTime.UtcNow.AddMinutes(16)); // 15 minutes + 1 minute tolerance
    }
    
    [Fact]
    public void GenerateJwtToken_MultipleCallsWithSameInputs_ReturnsValidTokens()
    {
        // Arrange
        var jwtOptions = CreateJwtOptions();
        var optionsMock = Substitute.For<IOptions<JwtOptions>>();
        optionsMock.Value.Returns(jwtOptions);

        var jwtService = new JwtService(optionsMock);

        // Act
        var token1 = jwtService.GenerateJwtToken(UserId, Username);
        var token2 = jwtService.GenerateJwtToken(UserId, Username);

        // Assert
        Assert.NotNull(token1);
        Assert.NotNull(token2);
        Assert.True(IsValidJwtFormat(token1));
        Assert.True(IsValidJwtFormat(token2));
        
        // Tokens may be the same if generated in the same second (JWT timestamps are in seconds)
        var tokenHandler = new JwtSecurityTokenHandler();
        var jsonToken1 = tokenHandler.ReadJwtToken(token1);
        var jsonToken2 = tokenHandler.ReadJwtToken(token2);
        
        // Both tokens should have the same claims
        Assert.Equal(jsonToken1.Subject, jsonToken2.Subject);
        Assert.Equal(jsonToken1.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Name)?.Value,
                     jsonToken2.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Name)?.Value);
    }

    [Fact]
    public void GenerateJwtToken_NullUserId_ThrowsNullReferenceException()
    {
        // Arrange
        var jwtOptions = CreateJwtOptions();
        var optionsMock = Substitute.For<IOptions<JwtOptions>>();
        optionsMock.Value.Returns(jwtOptions);

        var jwtService = new JwtService(optionsMock);

        // Act & Assert
        Assert.Throws<NullReferenceException>(() => jwtService.GenerateJwtToken(null!, Username));
    }

    [Fact]
    public void GenerateJwtToken_NullUsername_ThrowsArgumentNullException()
    {
        // Arrange
        var jwtOptions = CreateJwtOptions();
        var optionsMock = Substitute.For<IOptions<JwtOptions>>();
        optionsMock.Value.Returns(jwtOptions);

        var jwtService = new JwtService(optionsMock);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => jwtService.GenerateJwtToken(UserId, null!));
    }

    [Fact]
    public void GenerateJwtToken_DifferentJwtOptions_ProducesDifferentTokens()
    {
        // Arrange
        var jwtOptions1 = CreateJwtOptions();
        var jwtOptions2 = new JwtOptions
        {
            Issuer = "DifferentIssuer",
            Audience = "DifferentAudience",
            Key = "DifferentVeryLongSecretKeyForTestingPurposesOnly123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ9876543210"
        };

        var optionsMock1 = Substitute.For<IOptions<JwtOptions>>();
        optionsMock1.Value.Returns(jwtOptions1);
        
        var optionsMock2 = Substitute.For<IOptions<JwtOptions>>();
        optionsMock2.Value.Returns(jwtOptions2);

        var jwtService1 = new JwtService(optionsMock1);
        var jwtService2 = new JwtService(optionsMock2);

        // Act
        var token1 = jwtService1.GenerateJwtToken(UserId, Username);
        var token2 = jwtService2.GenerateJwtToken(UserId, Username);

        // Assert
        Assert.NotNull(token1);
        Assert.NotNull(token2);
        Assert.NotEqual(token1, token2);

        var tokenHandler = new JwtSecurityTokenHandler();
        var jsonToken1 = tokenHandler.ReadJwtToken(token1);
        var jsonToken2 = tokenHandler.ReadJwtToken(token2);

        Assert.Equal(jwtOptions1.Issuer, jsonToken1.Issuer);
        Assert.Equal(jwtOptions2.Issuer, jsonToken2.Issuer);
        Assert.Contains(jwtOptions1.Audience, jsonToken1.Audiences);
        Assert.Contains(jwtOptions2.Audience, jsonToken2.Audiences);
    }

    private static JwtOptions CreateJwtOptions()
    {
        return new JwtOptions
        {
            Issuer = TestIssuer,
            Audience = TestAudience,
            Key = TestKey
        };
    }

    private static bool IsValidJwtFormat(string token)
    {
        if (string.IsNullOrEmpty(token))
            return false;

        var parts = token.Split('.');
        return parts.Length == 3; // JWT should have 3 parts: header.payload.signature
    }
}