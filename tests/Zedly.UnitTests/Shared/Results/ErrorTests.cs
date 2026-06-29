using Bogus;
using Shouldly;
using Zedly.Api.Shared.Results;

namespace Zedly.UnitTests.Shared.Results;

public sealed class ErrorTests
{
    private readonly Faker _faker = new();

    [Fact]
    public void NotFound_DeveCriarErroComTipoNotFoundEMensagemInformada()
    {
        // Arrange
        var mensagem = _faker.Lorem.Sentence();

        // Act
        var erro = Error.NotFound(mensagem);

        // Assert
        erro.Type.ShouldBe(ErrorType.NotFound);
        erro.Message.ShouldBe(mensagem);
        erro.Details.ShouldBeNull();
    }

    [Fact]
    public void BadRequest_DeveCriarErroComTipoBadRequestEDetalhesInformados()
    {
        // Arrange
        var mensagem = _faker.Lorem.Sentence();
        var detalhes = new Dictionary<string, string[]>
        {
            [_faker.Database.Column()] = [_faker.Lorem.Sentence()]
        };

        // Act
        var erro = Error.BadRequest(mensagem, detalhes);

        // Assert
        erro.Type.ShouldBe(ErrorType.BadRequest);
        erro.Message.ShouldBe(mensagem);
        erro.Details.ShouldBe(detalhes);
    }

    [Fact]
    public void Conflict_DeveCriarErroComTipoConflictEMensagemInformada()
    {
        // Arrange
        var mensagem = _faker.Lorem.Sentence();

        // Act
        var erro = Error.Conflict(mensagem);

        // Assert
        erro.Type.ShouldBe(ErrorType.Conflict);
        erro.Message.ShouldBe(mensagem);
    }

    [Fact]
    public void Unauthorized_DeveCriarErroComTipoUnauthorizedEMensagemInformada()
    {
        // Arrange
        var mensagem = _faker.Lorem.Sentence();

        // Act
        var erro = Error.Unauthorized(mensagem);

        // Assert
        erro.Type.ShouldBe(ErrorType.Unauthorized);
        erro.Message.ShouldBe(mensagem);
    }

    [Fact]
    public void Forbidden_DeveCriarErroComTipoForbiddenEMensagemInformada()
    {
        // Arrange
        var mensagem = _faker.Lorem.Sentence();

        // Act
        var erro = Error.Forbidden(mensagem);

        // Assert
        erro.Type.ShouldBe(ErrorType.Forbidden);
        erro.Message.ShouldBe(mensagem);
    }

    [Fact]
    public void InternalServer_DeveCriarErroComTipoInternalServerErrorEMensagemInformada()
    {
        // Arrange
        var mensagem = _faker.Lorem.Sentence();

        // Act
        var erro = Error.InternalServer(mensagem);

        // Assert
        erro.Type.ShouldBe(ErrorType.InternalServerError);
        erro.Message.ShouldBe(mensagem);
    }
}