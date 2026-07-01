using Bogus;
using FluentValidation;
using Mediator;
using NSubstitute;
using Shouldly;
using Zedly.Api.Shared.Behaviors;
using Zedly.Api.Shared.Results;
using FluentValidationResult = FluentValidation.Results.ValidationResult;
using ValidationFailure = FluentValidation.Results.ValidationFailure;

namespace Zedly.UnitTests.Shared.Behaviors;

public sealed record RequisicaoFake(string Valor) : IMessage;

public sealed record RespostaFake(string Valor);

public sealed class ValidationBehaviorTests
{
    private const string TestClass = nameof(ValidationBehavior<,>);

    private readonly Faker _faker = new();

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Deve chamar o próximo delegate quando não existirem validators.")]
    public async Task Handle_DeveChamarProximoDelegate_QuandoNaoExistiremValidators()
    {
        // Arrange
        var behavior = new ValidationBehavior<RequisicaoFake, Result<RespostaFake>>(
            Array.Empty<IValidator<RequisicaoFake>>());
        var requisicao = new RequisicaoFake(_faker.Random.Word());
        var respostaEsperada = Result<RespostaFake>.Ok(new RespostaFake(_faker.Random.Word()));
        var proximoFoiChamado = false;

        MessageHandlerDelegate<RequisicaoFake, Result<RespostaFake>> proximo = (_, _) =>
        {
            proximoFoiChamado = true;
            return ValueTask.FromResult(respostaEsperada);
        };

        // Act
        var resultado = await behavior.Handle(requisicao, proximo, CancellationToken.None);

        // Assert
        proximoFoiChamado.ShouldBeTrue();
        resultado.ShouldBe(respostaEsperada);
    }

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Deve chamar o próximo delegate quando a validação for bem-sucedida.")]
    public async Task Handle_DeveChamarProximoDelegate_QuandoValidacaoForBemSucedida()
    {
        // Arrange
        var validator = Substitute.For<IValidator<RequisicaoFake>>();
        validator.Validate(Arg.Any<IValidationContext>()).Returns(new FluentValidationResult());

        var behavior = new ValidationBehavior<RequisicaoFake, Result<RespostaFake>>([validator]);
        var requisicao = new RequisicaoFake(_faker.Random.Word());
        var respostaEsperada = Result<RespostaFake>.Ok(new RespostaFake(_faker.Random.Word()));
        var proximoFoiChamado = false;

        MessageHandlerDelegate<RequisicaoFake, Result<RespostaFake>> proximo = (_, _) =>
        {
            proximoFoiChamado = true;
            return ValueTask.FromResult(respostaEsperada);
        };

        // Act
        var resultado = await behavior.Handle(requisicao, proximo, CancellationToken.None);

        // Assert
        proximoFoiChamado.ShouldBeTrue();
        resultado.ShouldBe(respostaEsperada);
    }

    [Trait(TestClass, "Failure")]
    [Fact(DisplayName = "Deve retornar erro BadRequest quando a validação falhar.")]
    public async Task Handle_DeveRetornarErroBadRequest_QuandoValidacaoFalhar()
    {
        // Arrange
        var mensagemDeErro = _faker.Lorem.Sentence();
        var validator = Substitute.For<IValidator<RequisicaoFake>>();
        validator.Validate(Arg.Any<IValidationContext>())
            .Returns(new FluentValidationResult([new ValidationFailure(nameof(RequisicaoFake.Valor), mensagemDeErro)]));

        var behavior = new ValidationBehavior<RequisicaoFake, Result<RespostaFake>>([validator]);
        var requisicao = new RequisicaoFake(_faker.Random.Word());

        MessageHandlerDelegate<RequisicaoFake, Result<RespostaFake>> proximo =
            (_, _) => throw new InvalidOperationException("O próximo delegate não deveria ser chamado.");

        // Act
        var resultado = await behavior.Handle(requisicao, proximo, CancellationToken.None);

        // Assert
        resultado.IsFailure.ShouldBeTrue();
        resultado.Error!.Type.ShouldBe(ErrorType.BadRequest);
        resultado.Error.Message.ShouldBe("Dados inválidos.");
        resultado.Error.Details!["Valor"].ShouldContain(mensagemDeErro);
    }

    [Trait(TestClass, "Failure")]
    [Fact(DisplayName = "Deve agrupar mensagens por propriedade quando múltiplos validators falharem na mesma propriedade.")]
    public async Task Handle_DeveAgruparMensagensPorPropriedade_QuandoMultiplosValidatorsFalharemNaMesmaPropriedade()
    {
        // Arrange
        var primeiraMensagem = _faker.Lorem.Sentence();
        var segundaMensagem = _faker.Lorem.Sentence();

        var primeiroValidator = Substitute.For<IValidator<RequisicaoFake>>();
        primeiroValidator.Validate(Arg.Any<IValidationContext>())
            .Returns(new FluentValidationResult([new ValidationFailure("Valor", primeiraMensagem)]));

        var segundoValidator = Substitute.For<IValidator<RequisicaoFake>>();
        segundoValidator.Validate(Arg.Any<IValidationContext>())
            .Returns(new FluentValidationResult([new ValidationFailure("Valor", segundaMensagem)]));

        var behavior = new ValidationBehavior<RequisicaoFake, Result<RespostaFake>>([primeiroValidator, segundoValidator]);
        var requisicao = new RequisicaoFake(_faker.Random.Word());

        MessageHandlerDelegate<RequisicaoFake, Result<RespostaFake>> proximo =
            (_, _) => throw new InvalidOperationException("O próximo delegate não deveria ser chamado.");

        // Act
        var resultado = await behavior.Handle(requisicao, proximo, CancellationToken.None);

        // Assert
        resultado.Error!.Details!["Valor"].ShouldBe([primeiraMensagem, segundaMensagem]);
    }
}