using Communication.Contracts.Requests;
using System.ComponentModel.DataAnnotations;

namespace Communication.Server.Features.Auth;

public static class AuthValidator
{
    public static Dictionary<string, string[]> Validate(RegisterRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        if ((request.DisplayName?.Trim().Length ?? 0) is < 2 or > 40)
            errors["displayName"] = ["O nome deve ter entre 2 e 40 caracteres."];
        var email = request.Email?.Trim() ?? "";
        if (email.Length is 0 or > 254 || !new EmailAddressAttribute().IsValid(email))
            errors["email"] = ["Informe um e-mail válido com até 254 caracteres."];
        if (request.Password is null || request.Password.Length is < 12 or > 128)
            errors["password"] = ["A senha deve ter entre 12 e 128 caracteres."];
        return errors;
    }
}
