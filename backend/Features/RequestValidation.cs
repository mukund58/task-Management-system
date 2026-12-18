using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Features;

public static class RequestValidation
{
    public static Dictionary<string, string[]> Validate(object input)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(input, new ValidationContext(input), results, true);

        return results
            .SelectMany(result =>
                (result.MemberNames.Any() ? result.MemberNames : ["request"])
                    .Select(member => new
                    {
                        Member = member,
                        Message = result.ErrorMessage ?? "The value is invalid."
                    }))
            .GroupBy(error => error.Member)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.Message).ToArray());
    }
}
