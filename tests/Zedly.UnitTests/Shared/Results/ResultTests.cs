using Bogus;
using Shouldly;
using Zedly.Api.Shared.Results;

namespace Zedly.UnitTests.Shared.Results;

public sealed class ResultTests
{
    private const string TestClass = nameof(Result);

    private readonly Faker _faker = new();

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Success deve retornar resultado com sucesso, sem erro.")]
    public void Success_DeveRetornarResultadoComSucesso_SemErro()
    {
        // Act
        var resultado = Result.Success();

        // Assert
        resultado.IsSuccess.ShouldBeTrue();
        resultado.IsFailure.ShouldBeFalse();
        resultado.Error.ShouldBeNull();
    }

    [Trait(TestClass, "Failure")]
    [Fact(DisplayName = "Fail deve retornar resultado com falha, contendo o erro informado.")]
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

    [Trait(TestClass, "Failure")]
    [Fact(DisplayName = "Operador implícito deve converter erro em resultado com falha.")]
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
    private const string TestClass = nameof(Result<>);

    private readonly Faker _faker = new();

    private sealed record ValorFake(string Texto);

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Ok deve retornar resultado com sucesso, contendo o valor informado.")]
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

    [Trait(TestClass, "Failure")]
    [Fact(DisplayName = "Fail deve retornar resultado com falha, sem valor associado.")]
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

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Operador implícito deve converter valor em resultado com sucesso.")]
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

    [Trait(TestClass, "Failure")]
    [Fact(DisplayName = "Operador implícito deve converter erro em resultado com falha.")]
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