using Microsoft.AspNetCore.Identity;

namespace NexoTurno.Infrastructure.Identity;

public sealed class SpanishIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError DefaultError() => Error("La operación no pudo completarse.");
    public override IdentityError DuplicateEmail(string email) => Error("Ya existe una cuenta con ese correo electrónico.");
    public override IdentityError DuplicateUserName(string userName) => Error("Ya existe una cuenta con ese usuario.");
    public override IdentityError InvalidEmail(string? email) => Error("Escribe un correo electrónico válido.");
    public override IdentityError PasswordRequiresDigit() => Error("La contraseña debe incluir al menos un número.");
    public override IdentityError PasswordRequiresLower() => Error("La contraseña debe incluir al menos una letra minúscula.");
    public override IdentityError PasswordRequiresUpper() => Error("La contraseña debe incluir al menos una letra mayúscula.");
    public override IdentityError PasswordRequiresNonAlphanumeric() => Error("La contraseña debe incluir al menos un símbolo.");
    public override IdentityError PasswordTooShort(int length) => Error($"La contraseña debe tener al menos {length} caracteres.");
    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) => Error($"La contraseña debe incluir al menos {uniqueChars} caracteres diferentes.");

    private static IdentityError Error(string description) => new() { Code = "IdentityError", Description = description };
}
