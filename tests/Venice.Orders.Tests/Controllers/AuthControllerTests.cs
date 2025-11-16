using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using System.IdentityModel.Tokens.Jwt;
using Venice.Orders.Api.Controllers;
using Xunit;

namespace Venice.Orders.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IConfiguration> _configurationMock;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _configurationMock = new Mock<IConfiguration>();
        SetupDefaultConfiguration();
        _controller = new AuthController(_configurationMock.Object);
    }

    private void SetupDefaultConfiguration()
    {
        var jwtSectionMock = new Mock<IConfigurationSection>();
        jwtSectionMock.Setup(x => x["Key"]).Returns("VeniceOrdersSecretKeyForTestingPurposesOnly123456789");
        jwtSectionMock.Setup(x => x["Issuer"]).Returns("VeniceOrders");
        jwtSectionMock.Setup(x => x["Audience"]).Returns("VeniceOrders");
        jwtSectionMock.Setup(x => x["ExpirationMinutes"]).Returns("60");

        _configurationMock.Setup(x => x.GetSection("Jwt")).Returns(jwtSectionMock.Object);
        _configurationMock.Setup(x => x["Jwt:Key"]).Returns("VeniceOrdersSecretKeyForTestingPurposesOnly123456789");
        _configurationMock.Setup(x => x["Jwt:Issuer"]).Returns("VeniceOrders");
        _configurationMock.Setup(x => x["Jwt:Audience"]).Returns("VeniceOrders");
        _configurationMock.Setup(x => x["Jwt:ExpirationMinutes"]).Returns("60");
    }

    [Fact]
    public void Login_DeveRetornarOk_QuandoCredenciaisValidas()
    {
        // Arrange
        var request = new LoginRequest
        {
            Username = "usuario_teste",
            Password = "senha_teste"
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<OkObjectResult>();
        
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.Value.Should().NotBeNull();
        
        // Usar reflection para acessar a propriedade token
        var tokenProperty = okResult.Value!.GetType().GetProperty("token");
        tokenProperty.Should().NotBeNull();
        var token = tokenProperty!.GetValue(okResult.Value) as string;
        token.Should().NotBeNullOrEmpty();
        
        // Validar que é um JWT válido
        var handler = new JwtSecurityTokenHandler();
        handler.CanReadToken(token).Should().BeTrue();
    }

    [Fact]
    public void Login_DeveRetornarUnauthorized_QuandoUsernameVazio()
    {
        // Arrange
        var request = new LoginRequest
        {
            Username = "",
            Password = "senha_teste"
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<UnauthorizedObjectResult>();
        
        var unauthorizedResult = result as UnauthorizedObjectResult;
        unauthorizedResult!.Value.Should().NotBeNull();
    }

    [Fact]
    public void Login_DeveRetornarUnauthorized_QuandoPasswordVazio()
    {
        // Arrange
        var request = new LoginRequest
        {
            Username = "usuario_teste",
            Password = ""
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<UnauthorizedObjectResult>();
        
        var unauthorizedResult = result as UnauthorizedObjectResult;
        unauthorizedResult!.Value.Should().NotBeNull();
    }

    [Fact]
    public void Login_DeveRetornarUnauthorized_QuandoUsernameEPasswordVazios()
    {
        // Arrange
        var request = new LoginRequest
        {
            Username = "",
            Password = ""
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public void Login_DeveRetornarUnauthorized_QuandoUsernameNulo()
    {
        // Arrange
        var request = new LoginRequest
        {
            Username = null!,
            Password = "senha_teste"
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public void Login_DeveRetornarUnauthorized_QuandoPasswordNulo()
    {
        // Arrange
        var request = new LoginRequest
        {
            Username = "usuario_teste",
            Password = null!
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public void Login_DeveRetornarUnauthorized_QuandoUsernameApenasEspacos()
    {
        // Arrange
        var request = new LoginRequest
        {
            Username = "   ",
            Password = "senha_teste"
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public void Login_DeveGerarTokenComClaimsCorretos()
    {
        // Arrange
        var username = "usuario_teste";
        var request = new LoginRequest
        {
            Username = username,
            Password = "senha_teste"
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        var okResult = result as OkObjectResult;
        var tokenProperty = okResult!.Value.GetType().GetProperty("token");
        var token = tokenProperty!.GetValue(okResult.Value) as string;
        
        var handler = new JwtSecurityTokenHandler();
        var jsonToken = handler.ReadJwtToken(token);
        
        // JWT mapeia ClaimTypes.Name para "unique_name" e ClaimTypes.NameIdentifier para "nameid"
        jsonToken.Claims.Should().Contain(c => (c.Type == System.Security.Claims.ClaimTypes.Name || c.Type == "unique_name") && c.Value == username);
        jsonToken.Claims.Should().Contain(c => (c.Type == System.Security.Claims.ClaimTypes.NameIdentifier || c.Type == "nameid") && c.Value == username);
        jsonToken.Claims.Should().Contain(c => c.Type == JwtRegisteredClaimNames.Jti);
    }

    [Fact]
    public void Login_DeveUsarConfiguracaoJwt_QuandoFornecida()
    {
        // Arrange
        var customIssuer = "CustomIssuer";
        var customAudience = "CustomAudience";
        var customExpiration = "120";

        _configurationMock.Setup(x => x["Jwt:Issuer"]).Returns(customIssuer);
        _configurationMock.Setup(x => x["Jwt:Audience"]).Returns(customAudience);
        _configurationMock.Setup(x => x["Jwt:ExpirationMinutes"]).Returns(customExpiration);

        var controller = new AuthController(_configurationMock.Object);
        var request = new LoginRequest
        {
            Username = "usuario_teste",
            Password = "senha_teste"
        };

        // Act
        var result = controller.Login(request);

        // Assert
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        var tokenProperty = okResult!.Value!.GetType().GetProperty("token");
        tokenProperty.Should().NotBeNull();
        var token = tokenProperty!.GetValue(okResult.Value) as string;
        token.Should().NotBeNullOrEmpty();
        
        var handler = new JwtSecurityTokenHandler();
        var jsonToken = handler.ReadJwtToken(token!);
        
        jsonToken.Issuer.Should().Be(customIssuer);
        jsonToken.Audiences.Should().Contain(customAudience);
    }

    [Fact]
    public void Login_DeveUsarValoresPadrao_QuandoConfiguracaoNaoFornecida()
    {
        // Arrange
        var emptyConfigMock = new Mock<IConfiguration>();
        emptyConfigMock.Setup(x => x["Jwt:Key"]).Returns("VeniceOrdersSecretKeyForTestingPurposesOnly123456789");
        emptyConfigMock.Setup(x => x["Jwt:Issuer"]).Returns((string?)null);
        emptyConfigMock.Setup(x => x["Jwt:Audience"]).Returns((string?)null);
        emptyConfigMock.Setup(x => x["Jwt:ExpirationMinutes"]).Returns((string?)null);

        var controller = new AuthController(emptyConfigMock.Object);
        var request = new LoginRequest
        {
            Username = "usuario_teste",
            Password = "senha_teste"
        };

        // Act
        var result = controller.Login(request);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<OkObjectResult>();
        
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        var tokenProperty = okResult!.Value!.GetType().GetProperty("token");
        tokenProperty.Should().NotBeNull();
        var token = tokenProperty!.GetValue(okResult.Value) as string;
        token.Should().NotBeNullOrEmpty();
        
        var handler = new JwtSecurityTokenHandler();
        var jsonToken = handler.ReadJwtToken(token!);
        
        jsonToken.Issuer.Should().Be("VeniceOrders");
        jsonToken.Audiences.Should().Contain("VeniceOrders");
    }
}

