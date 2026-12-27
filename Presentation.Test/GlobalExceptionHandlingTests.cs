using System.Text.Json;
using Application.Resources;
using Domain.Exceptions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Moq;
using Presentation.Middlewares;

namespace Presentation.Test;

public class GlobalExceptionHandlingTests
{
    [Fact]
    public async Task InvokeAsync_WithNoException_ShouldCallNextDelegate()
    {
        //arrange
        var mockNext = new Mock<RequestDelegate>();
        var context = new DefaultHttpContext();

        //act
        await CreateMiddleware(mockNext.Object, Environments.Development).InvokeAsync(context);

        //assert
        mockNext.Verify(n => n(context), Times.Once);
    }

    // Our own exceptions answer HTTP 200 and put the real code in the body
    [Fact]
    public async Task InvokeAsync_WithNotFoundException_ShouldReturn200With404InBody()
    {
        var (httpStatus, body) = await Run(new NotFoundException("Course", 5), Environments.Production);

        httpStatus.Should().Be(200);
        body.GetProperty("statusCode").GetInt32().Should().Be(404);
        body.GetProperty("status").GetBoolean().Should().BeFalse();
        body.GetProperty("message").GetString().Should().Be(NotFoundException.CustomMessage);
    }

    [Fact]
    public async Task InvokeAsync_WithUnexpectedExceptionInProduction_ShouldHideTheMessage()
    {
        var (httpStatus, body) = await Run(new Exception("secret detail"), Environments.Production);

        httpStatus.Should().Be(500);
        body.GetProperty("message").GetString().Should().Be(InternalServerErrorException.CustomMessage);
    }

    private static async Task<(int, JsonElement)> Run(Exception exception, string environment)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        await CreateMiddleware(_ => throw exception, environment).InvokeAsync(context);
        context.Response.Body.Position = 0;
        var body = await JsonDocument.ParseAsync(context.Response.Body);
        return (context.Response.StatusCode, body.RootElement);
    }

    private static GlobalExceptionHandling CreateMiddleware(RequestDelegate next, string environment)
    {
        var mockEnv = new Mock<IHostEnvironment>();
        mockEnv.Setup(e => e.EnvironmentName).Returns(environment);
        return new GlobalExceptionHandling(next, Mock.Of<ILogger<GlobalExceptionHandling>>(), mockEnv.Object, CreateLocalizer());
    }

    // Gives every key back as it is
    private static IStringLocalizer<SharedResource> CreateLocalizer()
    {
        var mock = new Mock<IStringLocalizer<SharedResource>>();
        mock.Setup(x => x[It.IsAny<string>()]).Returns((string key) => new LocalizedString(key, key));
        return mock.Object;
    }
}
