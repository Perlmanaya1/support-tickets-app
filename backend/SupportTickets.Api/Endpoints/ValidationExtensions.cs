using System.ComponentModel.DataAnnotations;

namespace SupportTickets.Api.Endpoints;

public static class ValidationExtensions
{
    public static bool TryValidate<T>(this T instance, out IDictionary<string, string[]> errors)
    {
        var context = new ValidationContext(instance!);
        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(instance!, context, results, validateAllProperties: true);

        errors = results
            .SelectMany(r => r.MemberNames.DefaultIfEmpty(string.Empty).Select(member => (member, r.ErrorMessage)))
            .GroupBy(x => x.member)
            .ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage ?? "Invalid value.").ToArray());

        return isValid;
    }
}
