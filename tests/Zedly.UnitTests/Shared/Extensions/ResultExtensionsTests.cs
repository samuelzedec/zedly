using Bogus;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Shouldly;
using Zedly.Api.Shared.Extensions;
using Zedly.Api.Shared.Results;

namespace Zedly.UnitTests.Shared.Extensions;

public sealed class ResultExtensionsTests
{
    private readonly Faker _faker = new();

    private sealed record ValorFake(string Texto);

    [Fact]
    public void ToActionResult_DeveRetornarNoContent_QuandoResultadoForSucesso()
    {
        // Arrange
        var resultado = Result.Success();

        // Act
        var acionResult = resultado.ToActionResult();

        // Assert
        var noContent = acionResult.ShouldBeOfType<NoContent>();
        noContent.StatusCode.ShouldBe(StatusCodes.Status204NoContent);
    }

    [Fact]
    public void ToActionResult_DeveRetornarJsonComStatusDoErro_QuandoResultadoForFalha()
    {
        // Arrange
        var erro = Error.NotFound(_faker.Lorem.Sentence());
        var resultado = Result.Fail(erro);

        // Act
        var acionResult = resultado.ToActionResult();

        // Assert
        var json = acionResult.ShouldBeOfType<JsonHttpResult<Error>>();
        json.StatusCode.ShouldBe((int)erro.Type);
        json.Value.ShouldBe(erro);
    }

    [Fact]
    public void ToActionResultGenerico_DeveRetornarOk_QuandoResultadoForSucessoESemLocationUri()
    {
        // Arrange
        var valor = new ValorFake(_faker.Lorem.Word());
        var resultado = Result<ValorFake>.Ok(valor);

        // Act
        var acionResult = resultado.ToActionResult();

        // Assert
        var ok = acionResult.ShouldBeOfType<Ok<ValorFake>>();
        ok.StatusCode.ShouldBe(StatusCodes.Status200OK);
        ok.Value.ShouldBe(valor);
    }

    [Fact]
    public void ToActionResultGenerico_DeveRetornarCreated_QuandoResultadoForSucessoEComLocationUri()
    {
        // Arrange
        var valor = new ValorFake(_faker.Lorem.Word());
        var locationUri = _faker.Internet.Url();
        var resultado = Result<ValorFake>.Ok(valor);

        // Act
        var acionResult = resultado.ToActionResult(locationUri);

        // Assert
        var created = acionResult.ShouldBeOfType<Created<ValorFake>>();
        created.StatusCode.ShouldBe(StatusCodes.Status201Created);
        created.Location.ShouldBe(locationUri);
        created.Value.ShouldBe(valor);
    }

    [Fact]
    public void ToActionResultGenerico_DeveRetornarJsonComStatusDoErro_QuandoResultadoForFalha()
    {
        // Arrange
        var erro = Error.Conflict(_faker.Lorem.Sentence());
        var resultado = Result<ValorFake>.Fail(erro);

        // Act
        var acionResult = resultado.ToActionResult();

        // Assert
        var json = acionResult.ShouldBeOfType<JsonHttpResult<Error>>();
        json.StatusCode.ShouldBe((int)erro.Type);
        json.Value.ShouldBe(erro);
    }

    [Fact]
    public void ToActionResultGenerico_DeveRetornarJsonComStatusDoErro_QuandoResultadoForFalhaMesmoComLocationUri()
    {
        // Arrange
        var erro = Error.BadRequest(_faker.Lorem.Sentence());
        var resultado = Result<ValorFake>.Fail(erro);

        // Act
        var acionResult = resultado.ToActionResult(_faker.Internet.Url());

        // Assert
        var json = acionResult.ShouldBeOfType<JsonHttpResult<Error>>();
        json.StatusCode.ShouldBe((int)erro.Type);
        json.Value.ShouldBe(erro);
    }
}