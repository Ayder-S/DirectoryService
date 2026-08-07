using DS.Application.Validation;
using DS.Contracts.Departments.Get;
using FluentValidation;
using Shared.Kernel.AppFails;
using Shared.Kernel.Constants;

namespace DS.Application.Features.Queries.Departments.GetDepartment;

public class GetDepartmentsRequestValidator : AbstractValidator<GetDepartmentsRequest>
{
    private const int MAX_PAGE_SIZE = 100;

    public GetDepartmentsRequestValidator()
    {
        RuleFor(dr => dr.Page)
            .GreaterThanOrEqualTo(1)
            .WithError(Error.Validation(
                "page.is.not.valid",
                "Номер страницы не может быть меньше 1",
                "page"));

        RuleFor(dr => dr.PageSize)
            .InclusiveBetween(1, MAX_PAGE_SIZE)
            .WithError(Error.Validation(
                "page_size.is.not.valid",
                $"Размер страницы может быть в диапазоне от 1 до {MAX_PAGE_SIZE}",
                "page_size"));

        RuleFor(dr => dr.Search)
            .MaximumLength(LengthConstants.Name.MAX_LENGTH)
            .WithError(Error.Validation(
                "search.is.not.valid",
                $"Строка поиска не может быть длиннее {LengthConstants.Name.MAX_LENGTH}",
                "search"));

        RuleFor(r => r.SortBy)
            .Must(DepartmentsSorting.IsAllowedField)
            .WithError(Error.Validation(
                "sort_by.is.not.valid",
                $"Сортировка возможна только по полям: {DepartmentsSorting.FieldsHint}",
                "sortBy"));

        RuleFor(r => r.SortDir)
            .Must(DepartmentsSorting.IsAllowedDirection)
            .WithError(Error.Validation(
                "sort_dir.is.not.valid",
                $"Направление сортировки может быть только: {DepartmentsSorting.DirectionsHint}", 
                "sortDir"));
    }
}
