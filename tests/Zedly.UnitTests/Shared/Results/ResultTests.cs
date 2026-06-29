using Bogus;
using Shouldly;
using Zedly.Api.Shared.Results;

namespace Zedly.UnitTests.Shared.Results;

public sealed class ResultTests
{
    private readonly Faker _faker = new();

    [Fact]
    public void Success_DeveRetornarResultadoComSucesso_SemErro()
    {
        // Act
        var resultado = Result.Success();

        // Assert
        resultado.IsSuccess.ShouldBeTrue();
        resultado.IsFailure.ShouldBeFalse();
        resultado.Error.ShouldBeNull();
    }

    [Fact]
    public void Fail_DeveRetornarResultadoComFalha_ContendoOErroInformado()
    {
        // Arrange
        var erro = Error.NotFound(_faker.Lorem.Sentence());

        // Act
        var resultado = Result.Fail(erro);

        // Assert
        resultado.IsSuccess.ShouldBeFalse();
        resultado.IsFailure.ShouldBeTrue();
        resultado.Error.ShouldBe(erro);
    }

    [Fact]
    public void OperadorImplicito_DeveConverterErroEmResultadoComFalha()
    {
        // Arrange
        var erro = Error.BadRequest(_faker.Lorem.Sentence());

        // Act
        Result resultado = erro;

        // Assert
        resultado.IsFailure.ShouldBeTrue();
        resultado.Error.ShouldBe(erro);
    }
}

public sealed class ResultOfTTests
{
    private readonly Faker _faker = new();

    private sealed record ValorFake(string Texto);

    [Fact]
    public void Ok_DeveRetornarResultadoComSucesso_ContendoOValorInformado()
    {
        // Arrange
        var valor = new ValorFake(_faker.Lorem.Word());

        // Act
        var resultado = Result<ValorFake>.Ok(valor);

        // Assert
        resultado.IsSuccess.ShouldBeTrue();
        resultado.Error.ShouldBeNull();
        resultado.Value.ShouldBe(valor);
    }

    [Fact]
    public void Fail_DeveRetornarResultadoComFalha_SemValorAssociado()
    {
        // Arrange
        var erro = Error.Conflict(_faker.Lorem.Sentence());

        // Act
        var resultado = Result<ValorFake>.Fail(erro);

        // Assert
        resultado.IsFailure.ShouldBeTrue();
        resultado.Error.ShouldBe(erro);
        resultado.Value.ShouldBeNull();
    }

    [Fact]
    public void OperadorImplicito_DeveConverterValorEmResultadoComSucesso()
    {
        // Arrange
        var valor = new ValorFake(_faker.Lorem.Word());

        // Act
        Result<ValorFake> resultado = valor;

        // Assert
        resultado.IsSuccess.ShouldBeTrue();
        resultado.Value.ShouldBe(valor);
    }

    [Fact]
    public void OperadorImplicito_DeveConverterErroEmResultadoComFalha()
    {
        // Arrange
        var erro = Error.Forbidden(_faker.Lorem.Sentence());

        // Act
        Result<ValorFake> resultado = erro;

        // Assert
        resultado.IsFailure.ShouldBeTrue();
        resultado.Error.ShouldBe(erro);
    }
}