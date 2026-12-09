using Amazon.DynamoDBv2.Model;
using FiiAnalytics.API.Controllers;
using FiiAnalytics.Application.DTOs;
using FiiAnalytics.Application.Interfaces;
using FiiAnalytics.Application.Queries;
using FiiAnalytics.Application.UseCases;
using FiiAnalytics.Domain.Entities;
using FiiAnalytics.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FiiAnalytics.Tests.API;

public class CarteiraControllerTests
{
    private readonly Mock<IStorageService> _storage = new(MockBehavior.Strict);
    private readonly Mock<IQueueService> _queue = new(MockBehavior.Strict);
    private readonly Mock<IImportacaoRepository> _importacoes = new(MockBehavior.Strict);
    private readonly Mock<IFiiRepository> _fundos = new(MockBehavior.Strict);

    private CarteiraController CriarController() => new(
        new ImportarCarteiraUseCase(_storage.Object, _queue.Object, _importacoes.Object),
        new GetRentabilidadeCarteiraHandler(_fundos.Object),
        new GetAtivoConsolidadoHandler(_fundos.Object),
        _importacoes.Object);

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("USER#")]
    public async Task ImportarCarteira_SemUsuario_RetornaBadRequest(string usuarioId)
    {
        using var arquivo = new MemoryStream([1]);
        var resultado = await CriarController().ImportarCarteira(
            usuarioId, new FormFile(arquivo, 0, arquivo.Length, "file", "carteira.csv"), CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(resultado);
        _storage.VerifyNoOtherCalls();
        _importacoes.VerifyNoOtherCalls();
        _queue.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ImportarCarteira_ArquivoVazio_RetornaBadRequest()
    {
        using var arquivo = new MemoryStream();
        var resultado = await CriarController().ImportarCarteira(
            "123", new FormFile(arquivo, 0, 0, "file", "carteira.csv"), CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(resultado);
        _storage.VerifyNoOtherCalls();
        _importacoes.VerifyNoOtherCalls();
        _queue.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ImportarCarteira_Valida_RetornaLocalizacaoDoStatusEPublicaEvento()
    {
        using var tokenSource = new CancellationTokenSource();
        using var arquivo = new MemoryStream([1, 2]);
        var file = new FormFile(arquivo, 0, arquivo.Length, "file", "carteira.csv");
        CarteiraImportadaEvent? evento = null;
        _storage.Setup(s => s.UploadFileAsync("fii-carteiras-bucket", It.IsAny<string>(), It.IsAny<Stream>()))
            .ReturnsAsync("arquivo");
        _importacoes.Setup(r => r.RegistrarAsync("123", It.IsAny<Guid>(), tokenSource.Token))
            .Returns(Task.CompletedTask);
        _queue.Setup(q => q.PublishEventAsync(
                "http://localstack:4566/000000000000/fii-importacao-queue", It.IsAny<CarteiraImportadaEvent>()))
            .Callback<string, CarteiraImportadaEvent>((_, item) => evento = item)
            .Returns(Task.CompletedTask);

        var resultado = await CriarController().ImportarCarteira(" USER#123 ", file, tokenSource.Token);

        var accepted = Assert.IsType<AcceptedAtActionResult>(resultado);
        var output = Assert.IsType<ImportarCarteiraOutput>(accepted.Value);
        Assert.True(output.Sucesso);
        Assert.NotNull(output.ImportacaoId);
        Assert.Equal(nameof(CarteiraController.ObterStatusImportacao), accepted.ActionName);
        Assert.Equal(output.ImportacaoId, accepted.RouteValues!["importacaoId"]);
        Assert.Equal($"carteiras/123/{output.ImportacaoId}_carteira.csv", output.S3Key);
        Assert.NotNull(evento);
        Assert.Equal("123", evento.UsuarioId);
        Assert.Equal("fii-carteiras-bucket", evento.BucketName);
        Assert.Equal(output.S3Key, evento.S3Key);
        Assert.Equal(output.ImportacaoId, evento.ImportacaoId);
        _storage.Verify(s => s.UploadFileAsync("fii-carteiras-bucket", output.S3Key, It.IsAny<Stream>()), Times.Once);
        _importacoes.Verify(r => r.RegistrarAsync("123", output.ImportacaoId.Value, tokenSource.Token), Times.Once);
        _queue.VerifyAll();
    }

    [Theory]
    [InlineData("")]
    [InlineData("USER#")]
    public async Task ObterStatusImportacao_SemUsuario_RetornaBadRequest(string usuarioId)
    {
        var resultado = await CriarController().ObterStatusImportacao(usuarioId, Guid.NewGuid(), CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(resultado);
        _importacoes.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ObterStatusImportacao_NormalizaUsuarioERetornaResultado(bool existe)
    {
        var id = Guid.NewGuid();
        using var tokenSource = new CancellationTokenSource();
        var status = existe ? new ImportacaoStatusResponse(id, "RECEBIDO", DateTimeOffset.UtcNow, null) : null;
        _importacoes.Setup(r => r.ObterAsync("123", id, tokenSource.Token)).ReturnsAsync(status);

        var resultado = await CriarController().ObterStatusImportacao(" USER#123 ", id, tokenSource.Token);

        if (existe)
            Assert.Same(status, Assert.IsType<OkObjectResult>(resultado).Value);
        else
            Assert.IsType<NotFoundResult>(resultado);
        _importacoes.VerifyAll();
    }

    [Fact]
    public async Task GetRentabilidade_RetornaCalculoDaCarteira()
    {
        _fundos.Setup(r => r.ObterCarteiraComMetadadosAsync("123")).ReturnsAsync((
            [new Carteira { Ticker = "XPTO11", Quantidade = 2, PrecoMedio = 10m }],
            [new Fii { Ticker = "XPTO11", Cotacao = 12m, DividendYield = 6m }]));

        var resultado = await CriarController().GetRentabilidade(" 123 ");

        var resposta = Assert.IsType<CarteiraAnaliseResponse>(Assert.IsType<OkObjectResult>(resultado).Value);
        Assert.Equal(20m, resposta.TotalInvestido);
        Assert.Equal(24m, resposta.ValorAtual);
        _fundos.VerifyAll();
    }

    [Fact]
    public async Task GetAtivoConsolidado_SemUsuario_RetornaBadRequest()
    {
        var resultado = await CriarController().GetAtivoConsolidado("", "XPTO11");

        Assert.IsType<BadRequestObjectResult>(resultado);
        _fundos.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAtivoConsolidado_RetornaDadosDaCarteira()
    {
        _fundos.Setup(r => r.UsuarioExisteAsync("USER#123")).ReturnsAsync(true);
        _fundos.Setup(r => r.GetAsync("ATIVO#XPTO11", "METADATA"))
            .ReturnsAsync(new Dictionary<string, AttributeValue> { ["Cotacao"] = new() { N = "12" } });
        _fundos.Setup(r => r.ObterAtivoCarteiraAsync("USER#123", "XPTO11"))
            .ReturnsAsync(new Dictionary<string, AttributeValue> { ["PrecoMedio"] = new() { N = "10" } });

        var resultado = await CriarController().GetAtivoConsolidado("123", "xpto11");

        var resposta = Assert.IsType<FundoResponse>(Assert.IsType<OkObjectResult>(resultado).Value);
        Assert.Equal("XPTO11", resposta.Ticker);
        Assert.Equal(12m, resposta.CotacaoAtual);
        Assert.Equal(0.2m, resposta.Performance);
        _fundos.VerifyAll();
    }
}
