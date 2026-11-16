namespace PetGuardian.Domain.Common;

/// <summary>
/// Shared columns for every table: a UUID primary key and audit timestamps.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>Primary key (PostgreSQL uuid).</summary>
    public Guid Id { get; set; }

    /// <summary>When the row was created (UTC). Set automatically on save.</summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>When the row was last changed (UTC). Set automatically on save.</summary>
    public DateTimeOffset UpdatedAt { get; set; }
}
