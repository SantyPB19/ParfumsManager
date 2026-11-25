
namespace ParfumsManager.Application.Abstractions.Authentication;

public sealed record IdentityOperationResult(
    bool Succeeded,
    IdentityUserResult? User,
    IReadOnlyCollection<string> Errors);
