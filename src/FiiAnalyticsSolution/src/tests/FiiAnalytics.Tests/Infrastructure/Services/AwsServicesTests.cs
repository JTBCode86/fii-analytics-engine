using System.Text.Json;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.SQS;
using Amazon.SQS.Model;
using FiiAnalytics.Application.DTOs;
using FiiAnalytics.Infrastructure.Services;
using Moq;

namespace FiiAnalytics.Tests.Infrastructure.Services;

public class AwsServicesTests
{
    [Fact]
    public async Task UploadFileAsync_EnviaStreamAoBucketEChaveInformados()
    {
        var client = new Mock<IAmazonS3>(MockBehavior.Strict);
        using var stream = new MemoryStream([1, 2]);
        client.Setup(c => c.PutObjectAsync(It.IsAny<PutObjectRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PutObjectResponse());

        var chave = await new StorageService(client.Object).UploadFileAsync("bucket", "carteira.csv", stream);

        Assert.Equal("carteira.csv", chave);
        client.Verify(c => c.PutObjectAsync(It.Is<PutObjectRequest>(r =>
            r.BucketName == "bucket" && r.Key == chave && r.InputStream == stream && r.AutoCloseStream),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task PublishEventAsync_EnviaEventoSerializadoParaFila()
    {
        var client = new Mock<IAmazonSQS>(MockBehavior.Strict);
        SendMessageRequest? request = null;
        client.Setup(c => c.SendMessageAsync(It.IsAny<SendMessageRequest>(), It.IsAny<CancellationToken>()))
            .Callback<SendMessageRequest, CancellationToken>((message, _) => request = message)
            .ReturnsAsync(new SendMessageResponse());
        var evento = new CarteiraImportadaEvent("123", "chave", "bucket", DateTime.UtcNow, Guid.NewGuid());

        await new QueueService(client.Object).PublishEventAsync("fila", evento);

        Assert.NotNull(request);
        Assert.Equal("fila", request.QueueUrl);
        Assert.Equal(evento, JsonSerializer.Deserialize<CarteiraImportadaEvent>(request.MessageBody));
        client.VerifyAll();
    }

    [Fact]
    public async Task Servicos_PropagamErrosDosClientes()
    {
        var s3 = new Mock<IAmazonS3>();
        s3.Setup(c => c.PutObjectAsync(It.IsAny<PutObjectRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("S3 indisponível"));
        var sqs = new Mock<IAmazonSQS>();
        sqs.Setup(c => c.SendMessageAsync(It.IsAny<SendMessageRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("SQS indisponível"));
        using var stream = new MemoryStream([1]);

        await Assert.ThrowsAsync<InvalidOperationException>(() => new StorageService(s3.Object).UploadFileAsync("bucket", "key", stream));
        await Assert.ThrowsAsync<InvalidOperationException>(() => new QueueService(sqs.Object).PublishEventAsync("fila", new { id = 1 }));
    }
}
