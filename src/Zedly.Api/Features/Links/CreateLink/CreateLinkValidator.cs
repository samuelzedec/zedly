using FluentValidation;

namespace Zedly.Api.Features.Links.CreateLink;

internal sealed class CreateLinkValidator : AbstractValidator<CreateLinkCommand>
{
    public CreateLinkValidator()
    {
        RuleFor(c => c.OriginalUrl)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("A url não pode ser vazia.")
            .MaximumLength(2048)
            .WithMessage("A url deve ter no máximo 2048 caracteres.")
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
            .WithMessage("URL inválida");
    }
}