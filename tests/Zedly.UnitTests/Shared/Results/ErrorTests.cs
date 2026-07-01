using Bogus;
using Shouldly;
using Zedly.Api.Shared.Results;

namespace Zedly.UnitTests.Shared.Results;

public sealed class ErrorTests
{
    private const string TestClass = nameof(Error);

    private readonly Faker _faker = new();

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "NotFound deve criar erro com tipo NotFound e mensagem informada.")]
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

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "BadRequest deve criar erro com tipo BadRequest e detalhes informados.")]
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

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Conflict deve criar erro com tipo Conflict e mensagem informada.")]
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

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Unauthorized deve criar erro com tipo Unauthorized e mensagem informada.")]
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

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Forbidden deve criar erro com tipo Forbidden e mensagem informada.")]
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

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "InternalServer deve criar erro com tipo InternalServerError e mensagem informada.")]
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