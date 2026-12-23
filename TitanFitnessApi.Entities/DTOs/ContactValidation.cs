using System.ComponentModel.DataAnnotations;

namespace TitanFitnessApi.Entities.DTOs;

public sealed class BranchAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value is "Downtown Branch" or "Uptown Branch";
}

public sealed class ContactPhoneAttribute : RegularExpressionAttribute
{
    public ContactPhoneAttribute() : base(@"^\+?(?:[ ()-]*[0-9]){7,15}[ ()-]*$")
    {
        ErrorMessage = "Enter 7 to 15 digits with an optional country code.";
    }
}
