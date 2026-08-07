namespace DS.Application.Features.Queries.Departments.GetDepartment;

public static class DepartmentsSorting
{
    public const string ByName = "name";
    public const string ByCreatedAt = "createdAt";
    public const string Ascending = "asc";
    public const string Descending = "desc";

    private static readonly HashSet<string> AllowedFields =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ByName, ByCreatedAt,
        };

    private static readonly HashSet<string> AllowedDirections =
        new(StringComparer.OrdinalIgnoreCase)
        {
            Ascending, Descending,
        };

    public static bool IsAllowedField(string? value) 
        => value is null || AllowedFields.Contains(value);

    public static bool IsAllowedDirection(string? value) 
        => value is null || AllowedDirections.Contains(value);

    public static string FieldsHint
        => string.Join(", ", AllowedFields);

    public static string DirectionsHint 
        => string.Join(", ", AllowedDirections);
}