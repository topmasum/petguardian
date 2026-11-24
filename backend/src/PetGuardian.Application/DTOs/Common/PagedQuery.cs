namespace PetGuardian.Application.DTOs.Common;

/// <summary>Base class for list queries with paging.</summary>
public abstract class PagedQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
