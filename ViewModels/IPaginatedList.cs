namespace Pharmacy_chain.ViewModels;

public interface IPaginatedList
{
    int PageIndex { get; }
    int TotalPages { get; }
    int TotalCount { get; }
    int PageSize { get; }
    bool HasPrevious { get; }
    bool HasNext { get; }
}
