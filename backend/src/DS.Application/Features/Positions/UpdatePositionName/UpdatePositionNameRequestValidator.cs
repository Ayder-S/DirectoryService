using DS.Application.Validation;
using DS.Contracts.Positions.Update;
using DS.Domain.ValueObjects;
using FluentValidation;

namespace DS.Application.Features.Positions.UpdatePositionName;

public class UpdatePositionNameRequestValidator : AbstractValidator<UpdatePositionNameRequest>
{
    public UpdatePositionNameRequestValidator()
    {
        RuleFor(p => p.Name)
            .MustBeValueObject(Name.Create);
    }
}