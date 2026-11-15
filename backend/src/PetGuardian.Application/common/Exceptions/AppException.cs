namespace PetGuardian.Application.Common.Exceptions;

/// <summary>
/// Base class for expected business errors. The API layer turns these into
/// HTTP responses; the Application layer never touches HTTP itself.
/// </summary>
public abstract class AppException(string message, int statusCode, string title)
    : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public string Title { get; } = title;
}

/// <summary>The requested resource doesn't exist (or the user may not see it). → 404</summary>
public sealed class NotFoundException(string message)
    : AppException(message, 404, "Resource not found") { }

/// <summary>The user is logged in but not allowed to do this. → 403</summary>
public sealed class ForbiddenException(string message)
    : AppException(message, 403, "Forbidden") { }

/// <summary>The request clashes with the current state, e.g. an overlapping booking. → 409</summary>
public sealed class ConflictException(string message)
    : AppException(message, 409, "Conflict") { }

/// <summary>Valid input that breaks a business rule, e.g. reviewing an unfinished booking. → 422</summary>
public sealed class BusinessRuleException(string message)
    : AppException(message, 422, "Business rule violated") { }