using DS.Application.Validation;
using DS.Contracts.Positions.Create;
using DS.Domain.ValueObjects;
using FluentValidation;

namespace DS.Application.Features.Positions.CreatePosition;

public class CreatePositionRequestValidator : AbstractValidator<CreatePositionRequest>
{
    public CreatePositionRequestValidator()
    {
        RuleFor(p => p.Name)
            .MustBeValueObject(Name.Create);

        RuleFor(p => p.Description)
            .MustBeValueObject(Description.Create);
    }
}