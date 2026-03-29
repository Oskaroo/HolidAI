using FluentValidation.Results;

namespace HolidAI.BuildingBlocks.Common.Exceptions;

public class CustomValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }
    public string Summary { get; set; }
    public string ValidatorName { get; set; }

    public CustomValidationException() : base("One or more validation failures have occurred.")
    {
        Errors = new Dictionary<string, string[]>();
    }
    
    public CustomValidationException(IEnumerable<ValidationFailure> failures, string validatorName) : this()
    {
        Errors = failures
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
            .ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray());

        Summary = string.Join(",", Errors.Select(e => e.Value.FirstOrDefault()));
        ValidatorName = validatorName;
    }
}
