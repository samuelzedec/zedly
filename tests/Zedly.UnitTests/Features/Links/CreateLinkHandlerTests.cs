using Bogus;
using NSubstitute;
using Shouldly;
using Zedly.Api.Features.Links.CreateLink;
using Zedly.Api.Infrastructure.Persistence.Models;
using Zedly.Api.Shared.Repositories;
using Zedly.Api.Shared.Services;

namespace Zedly.UnitTests.Features.Links;

public sealed class CreateLinkHandlerTests
{
    private const string TestClass = nameof(CreateLinkHandler);

    private readonly Faker _faker = new();
    private readonly IShortcodeCounterService _shortcodeCounterService = Substitute.For<IShortcodeCounterService>();
    private readonly IHashService _hashService = Substitute.For<IHashService>();
    private readonly ILinkRepository _repository = Substitute.For<ILinkRepository>();
    private readonly CreateLinkHandler _handler;

    public CreateLinkHandlerTests()
        => _handler = new CreateLinkHandler(_shortcodeCounterService, _hashService, _repository);

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Deve retornar um shortcode gerado quando comando for válido.")]
    public async Task Handle_DeveRetornarShortcodeGerado_QuandoComandoForValido()
    {
        // Arrange
        var command = new CreateLinkCommand(_faker.Internet.Url());
        var contadorAtual = _faker.Random.Long(1, 1000);
        var shortcodeEsperado = _faker.Random.AlphaNumeric(6);

        _shortcodeCounterService.IncrementAsync().Returns(contadorAtual);
        _hashService.Encode(contadorAtual).Returns(shortcodeEsperado);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsSuccess.ShouldBeTrue();
        resultado.Value.ShouldNotBeNull();
        resultado.Value!.Shortcode.ShouldBe(shortcodeEsperado);
    }

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Deve persistir o link com a URL original e o shortcode corretos quando o comando for válido.")]
    public async Task Handle_DevePersistirLinkComUrlOriginalEShortcodeCorretos_QuandoComandoForValido()
    {
        // Arrange
        var urlOriginal = _faker.Internet.Url();
        var command = new CreateLinkCommand(urlOriginal);
        var contadorAtual = _faker.Random.Long(1, 1000);
        var shortcodeEsperado = _faker.Random.AlphaNumeric(6);

        _shortcodeCounterService.IncrementAsync().Returns(contadorAtual);
        _hashService.Encode(contadorAtual).Returns(shortcodeEsperado);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        await _repository.Received(1).CreateAsync(
            Arg.Is<Link>(link => link.OriginalUrl == urlOriginal && link.Shortcode == shortcodeEsperado),
            Arg.Any<CancellationToken>());
    }

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Deve salvar as alterações no repositório quando o link for criado.")]
    public async Task Handle_DeveSalvarAlteracoesNoRepositorio_QuandoLinkForCriado()
    {
        // Arrange
        var command = new CreateLinkCommand(_faker.Internet.Url());

        _shortcodeCounterService.IncrementAsync().Returns(_faker.Random.Long(1, 1000));
        _hashService.Encode(Arg.Any<long>()).Returns(_faker.Random.AlphaNumeric(6));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        await _repository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Deve codificar o valor retornado pelo contador quando o comando for válido.")]
    public async Task Handle_DeveCodificarOValorRetornadoPeloContador_QuandoComandoForValido()
    {
        // Arrange
        var command = new CreateLinkCommand(_faker.Internet.Url());
        var contadorAtual = _faker.Random.Long(1, 1000);

        _shortcodeCounterService.IncrementAsync().Returns(contadorAtual);
        _hashService.Encode(Arg.Any<long>()).Returns(_faker.Random.AlphaNumeric(6));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        await _shortcodeCounterService.Received(1).IncrementAsync();
        _hashService.Received(1).Encode(contadorAtual);
    }
}