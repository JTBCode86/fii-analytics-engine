using FiiAnalytics.API.Controllers;
using FiiAnalytics.Application.DTOs;
using FiiAnalytics.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FiiAnalytics.Tests.API;

public class ObservabilidadeControllerTests
{
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("USER#")]
    public async Task Consultar_IdentificadorVazio_RetornaBadRequest(string usuarioId)
    {
        var service = new Mock<IObservabilidadeService>(MockBehavior.Strict);
        var resultado = await new ObservabilidadeController(service.Object).Consultar(usuarioId, CancellationToken.None);
        Assert.IsType<BadRequestObjectResult>(resultado);
    }

    [Fact]
    public async Task Consultar_NormalizaIdentificadorERepassaCancelamento()
    {
        using var cancellation = new CancellationTokenSource();
        var resposta = new ObservabilidadeResponse(DateTimeOffset.UtcNow, [], []);
        var service = new Mock<IObservabilidadeService>(MockBehavior.Strict);
        service.Setup(s => s.ConsultarAsync("123", cancellation.Token)).ReturnsAsync(resposta);

        var resultado = await new ObservabilidadeController(service.Object).Consultar(" USER#123 ", cancellation.Token);

        Assert.Same(resposta, Assert.IsType<OkObjectResult>(resultado).Value);
        service.VerifyAll();
    }
}
