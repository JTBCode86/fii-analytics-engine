using FiiAnalytics.Domain.ValueObjects;

namespace FiiAnalytics.Tests.Domain;

public class AtivoCarteiraTests
{
    [Fact]
    public void CalcularCustoTotal_NormalizaTickerECalculaCusto()
    {
        var ativo = new AtivoCarteira(" hglg11 ", 3, 10.5m);

        Assert.Equal("HGLG11", ativo.Ticker);
        Assert.Equal(31.5m, ativo.CalcularCustoTotal());
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, -10)]
    public void Criacao_RejeitaQuantidadeOuPrecoNaoPositivos(int quantidade, int preco)
    {
        Assert.Throws<ArgumentException>(() => new AtivoCarteira("HGLG11", quantidade, preco));
    }
}
