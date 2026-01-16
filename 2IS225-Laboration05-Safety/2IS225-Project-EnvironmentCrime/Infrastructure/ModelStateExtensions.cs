using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json;

namespace _2IS225_Project_EnvironmentCrime.Extensions;

public static class ModelStateExtensions
{
    /// <summary>
    /// Serializes the validation errors in the specified <see cref="ModelStateDictionary"/> to a JSON string.
    /// </summary>
    /// <remarks>Only fields with validation errors are included in the resulting JSON. Fields without errors
    /// are omitted.</remarks>
    /// <param name="modelState">The <see cref="ModelStateDictionary"/> containing validation errors to serialize.</param>
    /// <returns>A JSON string representing the validation errors. The JSON object contains field names as keys and lists of
    /// error messages as values.</returns>
    public static string SerializeErrorsToJson(this ModelStateDictionary modelState)
    {
        var errors = modelState
            .Where(state => state.Value != null && state.Value.Errors.Any()) 
            .ToDictionary(
                state => state.Key, // Field name (key)
                state => state.Value!.Errors.Select(e => e.ErrorMessage).ToList() // List of error messages
            );

        return JsonSerializer.Serialize(errors); 
    }

    /// <summary>
    /// Restores validation errors to the specified <see cref="ModelStateDictionary"/> from a JSON string.
    /// </summary>
    /// <remarks>This method deserializes the provided JSON string into a dictionary and adds each error
    /// message to the  corresponding field in the <paramref name="modelState"/>. If the JSON string is invalid or does
    /// not  represent the expected structure, no errors will be added.</remarks>
    /// <param name="modelState">The <see cref="ModelStateDictionary"/> to which the errors will be added.</param>
    /// <param name="errorsJson">A JSON string representing a dictionary where the keys are field names and the values are lists of error
    /// messages. If the string is null or empty, no errors will be added.</param>
    public static void DeserializeErrorsFromJson(this ModelStateDictionary modelState, string errorsJson)
    {
        if (string.IsNullOrEmpty(errorsJson))
            return;

        var errors = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(errorsJson);

        if (errors != null)
        {
            foreach (var error in errors)
            {
                foreach (var errorMessage in error.Value)
                {
                    modelState.AddModelError(error.Key, errorMessage);
                }
            }
        }
    }
}