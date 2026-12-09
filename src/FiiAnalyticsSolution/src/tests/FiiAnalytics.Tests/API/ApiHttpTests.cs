using System.Net;
using System.Net.Http.Json;
using Amazon.DynamoDBv2.Model;
using FiiAnalytics.API.Controllers;
using FiiAnalytics.Domain.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;

namespace FiiAnalytics.Tests.API;

[CollectionDefinition("Ambiente AWS", DisableParallelization = true)]
public class AmbienteAwsCollection;

[Collection("Ambiente AWS")]
public class ApiHttpTests
{
    [Fact]
    public async Task Api_RetornaErrosDeDominioComoJsonERejeitaCabecalhoAusente()
    {
        var anteriores = new Dictionary<string, string?>();
        var ambiente = new Dictionary<string, string>
        {
            ["AWS_ACCESS_KEY_ID"] = "test",
            ["AWS_SECRET_ACCESS_KEY"] = "test",
            ["AWS_DEFAULT_REGION"] = "us-east-1",
        };
        foreach (var (nome, valor) in ambiente)
        {
            anteriores[nome] = Environment.GetEnvironmentVariable(nome);
            Environment.SetEnvironmentVariable(nome, valor);
        }

        try
        {
            var repo = new Mock<IFiiRepository>(MockBehavior.Strict);
            repo.Setup(r => r.UsuarioExisteAsync("USER#ausente")).ReturnsAsync(false);
            repo.Setup(r => r.UsuarioExisteAsync("USER#123")).ReturnsAsync(true);
            repo.Setup(r => r.GetAsync("ATIVO#HGLG11", "METADATA"))
                .ReturnsAsync(new Dictionary<string, AttributeValue>());
            repo.Setup(r => r.ObterAtivoCarteiraAsync("USER#123", "HGLG11"))
                .ReturnsAsync(new Dictionary<string, AttributeValue> { ["PrecoMedio"] = new() { N = "10" } });

            using var factory = new WebApplicationFactory<CarteiraController>().WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<IFiiRepository>();
                    services.AddSingleton(repo.Object);
                });
            });
            using var client = factory.CreateClient();

            var swagger = await client.GetAsync("/swagger/v1/swagger.json");
            Assert.Equal(HttpStatusCode.OK, swagger.StatusCode);

            var semCabecalho = await client.GetAsync("/api/v1/carteira/ativo/HGLG11");
            Assert.Equal(HttpStatusCode.BadRequest, semCabecalho.StatusCode);

            client.DefaultRequestHeaders.Add("X-Usuario-Id", "ausente");
            var naoEncontrado = await client.GetAsync("/api/v1/carteira/ativo/HGLG11");
            Assert.Equal(HttpStatusCode.NotFound, naoEncontrado.StatusCode);
            var erro404 = await naoEncontrado.Content.ReadFromJsonAsync<Dictionary<string, string>>();
            Assert.Contains("não encontrado", erro404!["error"]);

            client.DefaultRequestHeaders.Remove("X-Usuario-Id");
            client.DefaultRequestHeaders.Add("X-Usuario-Id", "123");
            var mercadoIndisponivel = await client.GetAsync("/api/v1/carteira/ativo/HGLG11");
            Assert.Equal(HttpStatusCode.ServiceUnavailable, mercadoIndisponivel.StatusCode);
            var erro503 = await mercadoIndisponivel.Content.ReadFromJsonAsync<Dictionary<string, string>>();
            Assert.Contains("HGLG11", erro503!["error"]);
            repo.VerifyAll();
        }
        finally
        {
            foreach (var (nome, valor) in anteriores)
                Environment.SetEnvironmentVariable(nome, valor);
        }
    }
}
